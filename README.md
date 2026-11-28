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
