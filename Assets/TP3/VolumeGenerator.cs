using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SphereVolume
{
    public Vector3 Centre;
    public float Rayon = 1f;
}

public enum Operateur { Union, Intersection }

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class VolumeGenerator : MonoBehaviour
{
    // Exercices 1 et 2 : plusieurs sphères (2 au départ)
    public List<SphereVolume> Spheres = new List<SphereVolume>
    {
        new SphereVolume { Centre = new Vector3(-0.5f, 0f, 0f), Rayon = 1f },
        new SphereVolume { Centre = new Vector3( 0.5f, 0f, 0f), Rayon = 1f }
    };

    // Exercice 3 : opérateur de mélange
    public Operateur Melange = Operateur.Union;

    // Exercice 4 : taille des cubes (résolution)
    public float TailleCube = 0.1f;

    bool[,,] plein;        // un cube est affiché ou non
    Vector3 origine;       // coin minimum de la boîte englobante
    Vector3Int dims;       // nombre de cubes sur chaque axe
    float taille;          // taille réelle d'un cube

    // 6 faces d'un cube : normale sortante, et deux axes u, v tels que u x v = normale
    static readonly Vector3Int[] Dirs =
    {
        new Vector3Int(1, 0, 0), new Vector3Int(-1, 0, 0),
        new Vector3Int(0, 1, 0), new Vector3Int(0, -1, 0),
        new Vector3Int(0, 0, 1), new Vector3Int(0, 0, -1)
    };
    static readonly Vector3[] U =
        { Vector3.up, Vector3.forward, Vector3.forward, Vector3.right, Vector3.right, Vector3.up };
    static readonly Vector3[] V =
        { Vector3.forward, Vector3.up, Vector3.right, Vector3.forward, Vector3.up, Vector3.right };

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
        if (Spheres == null || Spheres.Count == 0) return;

        // Boîte englobante de toutes les sphères
        Vector3 min = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
        Vector3 max = new Vector3(float.MinValue, float.MinValue, float.MinValue);
        foreach (SphereVolume s in Spheres)
        {
            min = Vector3.Min(min, s.Centre - Vector3.one * s.Rayon);
            max = Vector3.Max(max, s.Centre + Vector3.one * s.Rayon);
        }
        Vector3 dimensions = max - min;
        float plusGrand = Mathf.Max(dimensions.x, dimensions.y, dimensions.z);

        // Subdivision de la boîte en cubes (au plus 128 sur le plus grand axe, pour ne pas bloquer Unity)
        taille = Mathf.Max(TailleCube, plusGrand / 128f, 0.001f);
        origine = min;
        dims = new Vector3Int(
            Mathf.Max(1, Mathf.CeilToInt(dimensions.x / taille)),
            Mathf.Max(1, Mathf.CeilToInt(dimensions.y / taille)),
            Mathf.Max(1, Mathf.CeilToInt(dimensions.z / taille)));

        // Un cube est affiché selon l'opérateur, en testant son centre
        plein = new bool[dims.x, dims.y, dims.z];
        for (int i = 0; i < dims.x; i++)
            for (int j = 0; j < dims.y; j++)
                for (int k = 0; k < dims.z; k++)
                    plein[i, j, k] = Appartient(CentreCellule(i, j, k));

        Afficher();
    }

    Vector3 CentreCellule(int i, int j, int k)
    {
        return origine + new Vector3(i + 0.5f, j + 0.5f, k + 0.5f) * taille;
    }

    // Union : le point est dans au moins une sphère
    // Intersection : le point est dans toutes les sphères
    bool Appartient(Vector3 p)
    {
        bool union = false;
        bool intersection = true;
        foreach (SphereVolume s in Spheres)
        {
            bool dedans = Vector3.Distance(p, s.Centre) <= s.Rayon;
            union |= dedans;
            intersection &= dedans;
        }
        return Melange == Operateur.Union ? union : intersection;
    }

    bool Plein(int i, int j, int k)
    {
        if (i < 0 || j < 0 || k < 0 || i >= dims.x || j >= dims.y || k >= dims.z) return false;
        return plein[i, j, k];
    }

    // Construit un mesh avec uniquement les faces visibles des cubes
    // (une face est dessinée si le cube voisin est vide ou hors de la boîte)
    void Afficher()
    {
        List<Vector3> verts = new List<Vector3>();
        List<Vector3> normales = new List<Vector3>();
        List<int> tris = new List<int>();

        for (int i = 0; i < dims.x; i++)
            for (int j = 0; j < dims.y; j++)
                for (int k = 0; k < dims.z; k++)
                {
                    if (!Plein(i, j, k)) continue;
                    Vector3 c0 = origine + new Vector3(i, j, k) * taille;

                    for (int d = 0; d < 6; d++)
                    {
                        Vector3Int n = Dirs[d];
                        if (Plein(i + n.x, j + n.y, k + n.z)) continue;

                        Vector3 p = c0;
                        if (n.x > 0 || n.y > 0 || n.z > 0) p += (Vector3)n * taille;
                        Vector3 u = U[d] * taille;
                        Vector3 v = V[d] * taille;

                        int s = verts.Count;
                        verts.Add(p);
                        verts.Add(p + u);
                        verts.Add(p + u + v);
                        verts.Add(p + v);
                        for (int q = 0; q < 4; q++) normales.Add((Vector3)n);

                        tris.Add(s); tris.Add(s + 1); tris.Add(s + 2);
                        tris.Add(s); tris.Add(s + 2); tris.Add(s + 3);
                    }
                }

        Mesh mesh = new Mesh();
        mesh.name = "Volume";
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.SetVertices(verts);
        mesh.SetNormals(normales);
        mesh.SetTriangles(tris, 0);
        GetComponent<MeshFilter>().sharedMesh = mesh;
    }

    // Dessine la boîte englobante
    void OnDrawGizmos()
    {
        if (plein == null) return;

        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = Color.black;
        Vector3 taille3 = new Vector3(dims.x, dims.y, dims.z) * taille;
        Gizmos.DrawWireCube(origine + taille3 / 2f, taille3);
    }
}