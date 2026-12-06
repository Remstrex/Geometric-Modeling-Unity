using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

// Exercice 1: Chargement du maillage
public class MaillageOff
{
    public List<Vector3> Sommets = new List<Vector3>();
    public List<int> Triangles = new List<int>();          // 3 indices par facette
    public List<Vector3> NormalesFaces = new List<Vector3>(); // 1 normale par triangle
    public static MaillageOff Charger(string chemin)
    {
        string[] tok = File.ReadAllText(chemin).Split((char[])null, System.StringSplitOptions.RemoveEmptyEntries);
        MaillageOff m = new MaillageOff();

        int p = 1; // tok[0] = "OFF"
        int nbSommets = int.Parse(tok[p++]);
        int nbFacettes = int.Parse(tok[p++]);
        p++; // nombre d'arêtes, ignoré

        for (int i = 0; i < nbSommets; i++)
        {
            float x = float.Parse(tok[p++], CultureInfo.InvariantCulture);
            float y = float.Parse(tok[p++], CultureInfo.InvariantCulture);
            float z = float.Parse(tok[p++], CultureInfo.InvariantCulture);
            m.Sommets.Add(new Vector3(x, y, z));
        }

        for (int f = 0; f < nbFacettes; f++)
        {
            int n = int.Parse(tok[p++]);
            int[] idx = new int[n];
            for (int k = 0; k < n; k++) idx[k] = int.Parse(tok[p++]);

            // 3 sommets : un triangle (si n > 3, découpage en éventail)
            for (int k = 1; k < n - 1; k++)
            {
                m.Triangles.Add(idx[0]);
                m.Triangles.Add(idx[k]);
                m.Triangles.Add(idx[k + 1]);
            }
        }
        return m;
    }

    // Exercice 2 : Centre de gravité
    public void Centrer()
    {
        Vector3 g = Vector3.zero;
        foreach (Vector3 s in Sommets) g += s;
        g /= Sommets.Count;

        for (int i = 0; i < Sommets.Count; i++) Sommets[i] -= g;
    }

    // Exercice 3 : Normalisation
    public void Normaliser()
    {
        float max = 0f;
        foreach (Vector3 s in Sommets)
            max = Mathf.Max(max, Mathf.Abs(s.x), Mathf.Abs(s.y), Mathf.Abs(s.z));

        if (max == 0f) return;
        for (int i = 0; i < Sommets.Count; i++) Sommets[i] /= max;
    }

    // Exercice 4 : Calcul des normales
    public void CalculerNormales()
    {
        NormalesFaces.Clear();
        for (int t = 0; t < Triangles.Count; t += 3)
        {
            Vector3 a = Sommets[Triangles[t]];
            Vector3 b = Sommets[Triangles[t + 1]];
            Vector3 c = Sommets[Triangles[t + 2]];
            NormalesFaces.Add(Vector3.Cross(b - a, c - a).normalized);
        }
    }

    // Exercice 5 : retire n facettes (les dernières) et les sommets devenus inutiles
    public void RetirerFaces(int n)
    {
        n = Mathf.Clamp(n, 0, Triangles.Count / 3);
        Triangles.RemoveRange(Triangles.Count - 3 * n, 3 * n);

        int[] nouvelIndex = new int[Sommets.Count];
        for (int i = 0; i < nouvelIndex.Length; i++) nouvelIndex[i] = -1;

        List<Vector3> nouveauxSommets = new List<Vector3>();
        for (int i = 0; i < Triangles.Count; i++)
        {
            int ancien = Triangles[i];
            if (nouvelIndex[ancien] == -1)
            {
                nouvelIndex[ancien] = nouveauxSommets.Count;
                nouveauxSommets.Add(Sommets[ancien]);
            }
            Triangles[i] = nouvelIndex[ancien];
        }
        Sommets = nouveauxSommets;
    }

    // Exercice 5 : export au format OFF
    public void Exporter(string chemin)
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("OFF");
        sb.AppendLine(Sommets.Count + " " + (Triangles.Count / 3) + " 0");

        foreach (Vector3 s in Sommets)
            sb.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0} {1} {2}", s.x, s.y, s.z));

        for (int t = 0; t < Triangles.Count; t += 3)
            sb.AppendLine("3 " + Triangles[t] + " " + Triangles[t + 1] + " " + Triangles[t + 2]);

        File.WriteAllText(chemin, sb.ToString());
    }
}

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class OffGenerator : MonoBehaviour
{
    public string CheminFichier = "Assets/TP2/Off_Meshes/bunny.off"; 
    public string CheminExport = "Assets/TP2/export.off";
    public bool Centrer = true;
    public bool Normaliser = true;
    public bool NormalesParTriangle = true;
    public int NbFacettesARetirer = 10;

    MaillageOff maillage;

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
        if (!File.Exists(CheminFichier)) return;

        maillage = MaillageOff.Charger(CheminFichier);
        if (Centrer) maillage.Centrer();
        if (Normaliser) maillage.Normaliser();
        maillage.CalculerNormales();

        Afficher();
    }

    void Afficher()
    {
        Mesh mesh = new Mesh();
        mesh.name = "Off";
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;

        if (NormalesParTriangle)
        {
            // Sommets dupliqués par triangle pour pouvoir donner une normale à chaque face
            int n = maillage.Triangles.Count;
            Vector3[] v = new Vector3[n];
            Vector3[] normales = new Vector3[n];
            int[] t = new int[n];
            for (int i = 0; i < n; i++)
            {
                v[i] = maillage.Sommets[maillage.Triangles[i]];
                normales[i] = maillage.NormalesFaces[i / 3];
                t[i] = i;
            }
            mesh.vertices = v;
            mesh.triangles = t;
            mesh.normals = normales;
        }
        else
        {
            // Sommets partagés : normales lissées par Unity
            mesh.vertices = maillage.Sommets.ToArray();
            mesh.triangles = maillage.Triangles.ToArray();
            mesh.RecalculateNormals();
        }

        GetComponent<MeshFilter>().sharedMesh = mesh;
    }

    // Clic droit sur le composant dans l'Inspector -> "Retirer des facettes et exporter"
    [ContextMenu("Retirer des facettes et exporter")]
    void RetirerEtExporter()
    {
        if (maillage == null) return;

        maillage.RetirerFaces(NbFacettesARetirer);
        maillage.CalculerNormales();
        maillage.Exporter(CheminExport);
        Afficher();
    }
}