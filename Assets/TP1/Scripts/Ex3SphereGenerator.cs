using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class SphereGenerator : MonoBehaviour
{
    public float Rayon = 1f;
    public int Nb_Meridiens = 16;   // m >= 3
    public int Nb_Paralleles = 8;   // p >= 2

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
        // Sécurité : m >= 3 et p >= 2
        Nb_Meridiens = Mathf.Max(3, Nb_Meridiens);
        Nb_Paralleles = Mathf.Max(2, Nb_Paralleles);

        GetComponent<MeshFilter>().sharedMesh = CreerSphere();
    }

    Mesh CreerSphere()
    {
        Mesh mesh = new Mesh();
        mesh.name = "Sphere";

        int m = Nb_Meridiens;
        int p = Nb_Paralleles;

        // Sommets : parallèle k, méridien i -> index k * m + i
        // pôle Nord = p * m, pôle Sud = p * m + 1
        Vector3[] vertices = new Vector3[p * m + 2];
        for (int k = 0; k < p; k++)
        {
            float phi = Mathf.PI * (k + 1) / (p + 1);   // dans ]0, pi[
            for (int i = 0; i < m; i++)
            {
                float theta = 2f * Mathf.PI * i / m;    // dans [0, 2pi[
                vertices[k * m + i] = new Vector3(
                    Rayon * Mathf.Sin(phi) * Mathf.Cos(theta),
                    Rayon * Mathf.Cos(phi),
                    Rayon * Mathf.Sin(phi) * Mathf.Sin(theta));
            }
        }
        int nord = p * m;
        int sud = p * m + 1;
        vertices[nord] = new Vector3(0f, Rayon, 0f);
        vertices[sud] = new Vector3(0f, -Rayon, 0f);

        // Triangles : 2 par facette entre parallèles + 1 par méridien à chaque pôle
        int[] triangles = new int[((p - 1) * m * 2 + 2 * m) * 3];
        int t = 0;

        // Facettes entre deux parallèles consécutifs (en 2 triangles)
        for (int k = 0; k < p - 1; k++)
        {
            for (int i = 0; i < m; i++)
            {
                int j = (i + 1) % m;

                int haut_i = k * m + i;
                int haut_j = k * m + j;
                int bas_i = (k + 1) * m + i;
                int bas_j = (k + 1) * m + j;

                triangles[t++] = bas_i;
                triangles[t++] = haut_i;
                triangles[t++] = haut_j;

                triangles[t++] = bas_i;
                triangles[t++] = haut_j;
                triangles[t++] = bas_j;
            }
        }

        // Éventail autour du pôle Nord (premier parallèle)
        for (int i = 0; i < m; i++)
        {
            int j = (i + 1) % m;
            triangles[t++] = nord;
            triangles[t++] = j;
            triangles[t++] = i;
        }

        // Éventail autour du pôle Sud (dernier parallèle)
        int dernier = (p - 1) * m;
        for (int i = 0; i < m; i++)
        {
            int j = (i + 1) % m;
            triangles[t++] = sud;
            triangles[t++] = dernier + i;
            triangles[t++] = dernier + j;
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