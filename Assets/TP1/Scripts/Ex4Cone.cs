using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class ConeGenerator : MonoBehaviour
{
    public float Rayon = 1f;          // rayon de la base
    public float Hauteur = 2f;        // hauteur du cône complet (base -> pointe)
    public float HauteurCoupe = 1f;   // hauteur de troncature (>= Hauteur : pas de troncature)
    public int Nb_Meridiens = 16;     // m >= 3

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
        // Sécurité
        Nb_Meridiens = Mathf.Max(3, Nb_Meridiens);
        Hauteur = Mathf.Max(0.01f, Hauteur);
        HauteurCoupe = Mathf.Max(0.01f, HauteurCoupe);

        GetComponent<MeshFilter>().sharedMesh = CreerCone();
    }

    Mesh CreerCone()
    {
        Mesh mesh = new Mesh();
        mesh.name = "Cone";

        int m = Nb_Meridiens;
        bool tronque = HauteurCoupe < Hauteur;

        // Rayon au niveau de la coupe (thalès)
        float hautCone = tronque ? HauteurCoupe : Hauteur;
        float rayonHaut = tronque ? Rayon * (Hauteur - HauteurCoupe) / Hauteur : 0f;

        // Sommets :
        // base : P_i = i
        // tronqué : P'_i = m + i, centre bas = 2m, centre haut = 2m + 1
        // non tronqué : centre bas = m, pointe = m + 1
        int centreBas = tronque ? 2 * m : m;
        int haut = centreBas + 1;   // centre du disque du haut, ou pointe

        Vector3[] vertices = new Vector3[centreBas + 2];
        for (int i = 0; i < m; i++)
        {
            float a = 2f * Mathf.PI * i / m;
            float cos = Mathf.Cos(a);
            float sin = Mathf.Sin(a);

            vertices[i] = new Vector3(Rayon * cos, 0f, Rayon * sin);
            if (tronque)
                vertices[m + i] = new Vector3(rayonHaut * cos, hautCone, rayonHaut * sin);
        }
        vertices[centreBas] = new Vector3(0f, 0f, 0f);
        vertices[haut] = new Vector3(0f, hautCone, 0f);

        // Triangles : tronqué = 4m, non tronqué = 2m
        int[] triangles = new int[(tronque ? 4 : 2) * m * 3];
        int t = 0;
        for (int i = 0; i < m; i++)
        {
            int j = (i + 1) % m;

            // Disque du bas (éventail autour du centre)
            triangles[t++] = centreBas;
            triangles[t++] = i;
            triangles[t++] = j;

            if (tronque)
            {
                // Facette F_i = [P_i, P'_i, P'_{i+1}, P_{i+1}] en 2 triangles
                triangles[t++] = i;
                triangles[t++] = m + i;
                triangles[t++] = m + j;

                triangles[t++] = i;
                triangles[t++] = m + j;
                triangles[t++] = j;

                // Disque du haut (ordre inversé)
                triangles[t++] = haut;
                triangles[t++] = m + j;
                triangles[t++] = m + i;
            }
            else
            {
                // Facette latérale triangulaire : base + pointe
                triangles[t++] = i;
                triangles[t++] = haut;
                triangles[t++] = j;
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