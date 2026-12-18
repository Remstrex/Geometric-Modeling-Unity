**Modélisation géométrique**

dépôt de l'UE Modélisation géométrique, réalisés avec Unity 6.3 LTS.

**Utilisation**

Ouvrir le projet avec Unity Hub.
Ouvrir la scène Assets/Scenes/SampleScene : chaque forme y est déjà placée dans un GameObject.
Sélectionner un objet et modifier ses paramètres dans l'Inspector. La forme se met à jour directement dans la Scene view (mode Shaded Wireframe pour voir les triangles).

TP1 : Polyèdres et Quadriques ✅

**Scripts dans Assets/TP1/Scripts :**

- PlanGenerator : plan de Nb_Lignes × Nb_Colonnes cases, 2 triangles par case.
- CylindreGenerator : cylindre (rayon, hauteur, méridiens) fermé par deux disques en éventail autour d'un centre.
- SphereGenerator : sphère (rayon, méridiens, parallèles), un sommet par pôle relié en éventail au parallèle voisin.
- ConeGenerator : cône (rayon, hauteur, hauteur de coupe), tronqué si HauteurCoupe < Hauteur.

TP2 : Ouverture et sauvegarde de fichiers OFF ✅

**Script dans Assets/TP2/Scripts, fichiers .off dans Assets/TP2/Off_Meshes :**

- OffGenerator : charge un fichier .off (CheminFichier) et l'affiche.
- Classe MaillageOff : structure de données (sommets, triangles, normales) et chargement du fichier.
- Centrage sur le centre de gravité et normalisation des coordonnées entre -1 et 1 (cases Centrer et Normaliser).
- Normales calculées par triangle (case NormalesParTriangle, à comparer avec les normales lissées).
- Export : clic droit sur le composant → Retirer des facettes et exporter. Retire NbFacettesARetirer facettes et les sommets inutilisés, puis écrit le fichier CheminExport.

TP3 : Modèles volumiques ✅

**Script dans Assets/TP3 :**

- VolumeGenerator : énumération spatiale de sphères. La boîte englobante des sphères est subdivisée en cubes de côté TailleCube, et un cube est affiché si son centre est dans les sphères.
- Spheres : liste de sphères (centre, rayon), 2 au départ.
- Melange : Union (cube dans au moins une sphère) ou Intersection (cube dans toutes les sphères).
- TailleCube : règle la résolution du volume.
