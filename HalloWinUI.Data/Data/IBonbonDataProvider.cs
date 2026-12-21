using HalloWinUI.Data.Models;

namespace HalloWinUI.Data.Data
{
    /// <summary>
    /// Fournisseur de données pour les bonbons
    /// </summary>
    public interface IBonbonDataProvider
    {
        /// <summary>
        /// Retourne tous les bonbons d'une maison, triés par nom
        /// </summary>
        /// <param name="maisonId">L'identifiant de la maison</param>
        /// <returns>La liste des bonbons de la maison (vide si elle n'en a pas)</returns>
        List<Bonbon> GetBonbonsParMaison(int maisonId);

        /// <summary>
        /// Calcule la quantité totale de bonbons d'une maison : la somme des quantités de tous ses bonbons
        /// </summary>
        /// <param name="maisonId">L'identifiant de la maison</param>
        /// <returns>La quantité totale (0 si la maison n'a aucun bonbon)</returns>
        int GetQuantiteTotaleBonbons(int maisonId);

        /// <summary>
        /// Ajoute un nouveau bonbon dans la base de données
        /// </summary>
        /// <param name="bonbon">Le bonbon à ajouter (son MaisonId doit être rempli)</param>
        void AjouterBonbon(Bonbon bonbon);

        /// <summary>
        /// Modifie le nom, la quantité et la catégorie d'un bonbon existant.
        /// On ne fait rien si le bonbon n'existe pas.
        /// </summary>
        /// <param name="bonbon">Le bonbon contenant les nouvelles valeurs (et l'identifiant du bonbon à modifier)</param>
        void ModifierBonbon(Bonbon bonbon);

        /// <summary>
        /// Supprime un bonbon de la base de données. On ne fait rien si le bonbon n'existe pas.
        /// </summary>
        /// <param name="bonbonId">L'identifiant du bonbon à supprimer</param>
        void SupprimerBonbon(int bonbonId);
    }
}
