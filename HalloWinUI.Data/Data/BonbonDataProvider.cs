using HalloWinUI.Data.Models;

namespace HalloWinUI.Data.Data
{
    public class BonbonDataProvider : IBonbonDataProvider
    {
        private readonly HalloWinUIDbContext _context;

        public BonbonDataProvider(HalloWinUIDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retourne tous les bonbons d'une maison, triés par nom
        /// </summary>
        /// <param name="maisonId">L'identifiant de la maison</param>
        /// <returns>La liste des bonbons de la maison (vide si elle n'en a pas)</returns>
        public List<Bonbon> GetBonbonsParMaison(int maisonId)
        {
            // Q10 : on garde seulement les bonbons dont la clé étrangère pointe vers cette maison
            return _context.Bonbons
                .Where(b => b.MaisonId == maisonId)
                .OrderBy(b => b.Nom)
                .ToList();
        }

        /// <summary>
        /// Calcule la quantité totale de bonbons d'une maison : la somme des quantités de tous ses bonbons
        /// </summary>
        /// <param name="maisonId">L'identifiant de la maison</param>
        /// <returns>La quantité totale (0 si la maison n'a aucun bonbon)</returns>
        public int GetQuantiteTotaleBonbons(int maisonId)
        {
            // Q11 : Where garde les bonbons de la maison, Sum additionne leurs quantités.
            //       Sum retourne 0 s'il n'y a aucun bonbon (pas d'exception).
            return _context.Bonbons
                .Where(b => b.MaisonId == maisonId)
                .Sum(b => b.Quantite);
        }

        /// <summary>
        /// Ajoute un nouveau bonbon dans la base de données
        /// </summary>
        /// <param name="bonbon">Le bonbon à ajouter (son MaisonId doit être rempli)</param>
        public void AjouterBonbon(Bonbon bonbon)
        {
            // Q13 : Add prépare l'ajout, SaveChanges l'écrit dans la base (et remplit bonbon.Id)
            _context.Bonbons.Add(bonbon);
            _context.SaveChanges();
        }

        /// <summary>
        /// Modifie le nom, la quantité et la catégorie d'un bonbon existant.
        /// On ne fait rien si le bonbon n'existe pas.
        /// </summary>
        /// <param name="bonbon">Le bonbon contenant les nouvelles valeurs (et l'identifiant du bonbon à modifier)</param>
        public void ModifierBonbon(Bonbon bonbon)
        {
            // Q13 : le bonbon reçu est une copie (celle du formulaire).
            //       On relit l'original dans la base et on y recopie les nouvelles valeurs.
            Bonbon? bonbonExistant = _context.Bonbons.Find(bonbon.Id);

            if (bonbonExistant == null)
            {
                return;
            }

            bonbonExistant.Nom = bonbon.Nom;
            bonbonExistant.Quantite = bonbon.Quantite;
            bonbonExistant.Categorie = bonbon.Categorie;

            _context.SaveChanges();
        }

        /// <summary>
        /// Supprime un bonbon de la base de données. On ne fait rien si le bonbon n'existe pas.
        /// </summary>
        /// <param name="bonbonId">L'identifiant du bonbon à supprimer</param>
        public void SupprimerBonbon(int bonbonId)
        {
            // Q12 : Find cherche par clé primaire, Remove + SaveChanges supprime de la base
            Bonbon? bonbon = _context.Bonbons.Find(bonbonId);

            if (bonbon == null)
            {
                return;
            }

            _context.Bonbons.Remove(bonbon);
            _context.SaveChanges();
        }
    }
}
