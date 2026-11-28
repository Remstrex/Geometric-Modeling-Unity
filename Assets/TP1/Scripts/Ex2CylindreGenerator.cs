using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class CylindreGenerator : MonoBehaviour
{
    public float Rayon = 1f;
    public float Hauteur = 2f;
    public int Nb_Meridiens = 16;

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
        // Sécurité : au moins 3 méridiens
        Nb_Meridiens = Mathf.Max(3, Nb_Meridiens);

        GetComponent<MeshFilter>().sharedMesh = CreerCylindre();
    }

    Mesh CreerCylindre()
    {
        Mesh mesh = new Mesh();
        mesh.name = "Cylindre";

        int m = Nb_Meridiens;

        // Sommets : P_i = i, P'_i = m + i, centre bas = 2m, centre haut = 2m + 1
        Vector3[] vertices = new Vector3[2 * m + 2];
        for (int i = 0; i < m; i++)
        {
            float a = 2f * Mathf.PI * i / m;
            float x = Rayon * Mathf.Cos(a);
            float z = Rayon * Mathf.Sin(a);

            vertices[i] = new Vector3(x, 0f, z);
            vertices[m + i] = new Vector3(x, Hauteur, z);
        }
        vertices[2 * m] = new Vector3(0f, 0f, 0f);
        vertices[2 * m + 1] = new Vector3(0f, Hauteur, 0f);

        // Triangles : 2 par facette latérale + 1 par disque et par méridien
        int[] triangles = new int[4 * m * 3];
        int t = 0;
        for (int i = 0; i < m; i++)
        {
            int j = (i + 1) % m;

            // Facette F_i = [P_i, P'_i, P'_{i+1}, P_{i+1}] en 2 triangles
            triangles[t++] = i;
            triangles[t++] = m + i;
            triangles[t++] = m + j;

            triangles[t++] = i;
            triangles[t++] = m + j;
            triangles[t++] = j;

            // Disque du bas
            triangles[t++] = 2 * m;
            triangles[t++] = i;
            triangles[t++] = j;

            // Disque du haut
            triangles[t++] = 2 * m + 1;
            triangles[t++] = m + j;
            triangles[t++] = m + i;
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