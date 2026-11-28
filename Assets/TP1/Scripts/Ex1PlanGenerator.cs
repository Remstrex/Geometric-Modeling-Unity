using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class PlanGenerator : MonoBehaviour
{
    public int Nb_Lignes = 1;
    public int Nb_Colonnes = 1;
    public float Largeur = 2f;
    public float Hauteur = 1f;

    void OnEnable()
    {
        Generer();
    }

    void OnValidate()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.delayCall += () =>
        {
            if (this != null) Generer();
        };
#endif
    }

    void Generer()
    {
        // Sécurité : au moins 1 ligne et 1 colonne
        Nb_Lignes = Mathf.Max(1, Nb_Lignes);
        Nb_Colonnes = Mathf.Max(1, Nb_Colonnes);

        GetComponent<MeshFilter>().sharedMesh = CreerPlan();
    }

    Mesh CreerPlan()
    {
        Mesh mesh = new Mesh();
        mesh.name = "Plan";

        // Sommets : (Nb_Colonnes+1) * (Nb_Lignes+1)
        Vector3[] vertices = new Vector3[(Nb_Colonnes + 1) * (Nb_Lignes + 1)];
        for (int i = 0; i <= Nb_Lignes; i++)
        {
            for (int j = 0; j <= Nb_Colonnes; j++)
            {
                float x = (float)j / Nb_Colonnes * Largeur;
                float y = (float)i / Nb_Lignes * Hauteur;
                vertices[i * (Nb_Colonnes + 1) + j] = new Vector3(x, y, 0);
            }
        }

        // Triangles : 2 par case
        int[] triangles = new int[Nb_Lignes * Nb_Colonnes * 6];
        int t = 0;
        for (int i = 0; i < Nb_Lignes; i++)
        {
            for (int j = 0; j < Nb_Colonnes; j++)
            {
                int bg = i * (Nb_Colonnes + 1) + j;   // bas gauche
                int bd = bg + 1;                       // bas droite
                int hg = bg + (Nb_Colonnes + 1);       // haut gauche
                int hd = hg + 1;                       // haut droite

                // Triangle 1
                triangles[t++] = bg;
                triangles[t++] = hg;
                triangles[t++] = hd;
                // Triangle 2
                triangles[t++] = bg;
                triangles[t++] = hd;
                triangles[t++] = bd;
            }
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        return mesh;
    }

    // Dessine les arêtes de chaque triangle (visible avec Gizmos activés)
    void OnDrawGizmos()
    {
        MeshFilter mf = GetComponent<MeshFilter>();
        if (mf == null || mf.sharedMesh == null) return;

        Mesh m = mf.sharedMesh;
        Vector3[] v = m.vertices;
        int[] t = m.triangles;

        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = Color.black;

        for (int i = 0; i < t.Length; i += 3)
        {
            Gizmos.DrawLine(v[t[i]], v[t[i + 1]]);
            Gizmos.DrawLine(v[t[i + 1]], v[t[i + 2]]);
            Gizmos.DrawLine(v[t[i + 2]], v[t[i]]);
        }
    }
}