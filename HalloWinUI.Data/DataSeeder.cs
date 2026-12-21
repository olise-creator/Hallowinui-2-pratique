using HalloWinUI.Data.Models;
using HalloWinUI.Data.Models.EnumPersonnalises;

namespace HalloWinUI.Data
{
    public class DataSeeder
    {
        private readonly HalloWinUIDbContext _context;

        public DataSeeder(HalloWinUIDbContext context)
        {
            _context = context;
        }

        public void Seed()
        {
            // Seulement si les tables sont vides
            if (_context.Enfants.Any() || _context.Maisons.Any() || _context.Bonbons.Any())
            {
                return;
            }

            List<Maison> maisons = new List<Maison>
            {
                new Maison
                {
                    Adresse = "123 Rue des Fantômes",
                    CodePostal = "H2X 1Y7",
                    Ville = "Montréal",
                    EstSignalee = true
                },
                new Maison
                {
                    Adresse = "456 Avenue des Citrouilles",
                    CodePostal = "G1R 2B5",
                    Ville = "Québec",
                    EstSignalee = false
                },
                new Maison
                {
                    Adresse = "789 Boulevard Hanté",
                    CodePostal = "J4H 3M2",
                    Ville = "Longueuil",
                    EstSignalee = false
                },
                new Maison
                {
                    Adresse = "321 Chemin des Sorcières",
                    CodePostal = "H3Z 2Y7",
                    Ville = "Montréal",
                    EstSignalee = false
                }
            };

            _context.Maisons.AddRange(maisons);
            _context.SaveChanges();   // Les maisons ont maintenant leur Id

            List<Enfant> enfants = new List<Enfant>
            {
                new Enfant{ Nom = "Sophie" },
                new Enfant{ Nom = "Lucas" },
                new Enfant{ Nom = "Emma" }
            };

            _context.Enfants.AddRange(enfants);
            _context.SaveChanges();

            // Seeding des bonbons : 12 bonbons répartis sur les 4 maisons, catégories variées
            List<Bonbon> bonbons = new List<Bonbon>
            {
                new Bonbon { Nom = "Barre Mars", Quantite = 12, Categorie = CategorieBonbon.Chocolat, Maison = maisons[0] },
                new Bonbon { Nom = "Sucettes à l'érable", Quantite = 20, Categorie = CategorieBonbon.Sucreries, Maison = maisons[0] },
                new Bonbon { Nom = "Chips au ketchup", Quantite = 8, Categorie = CategorieBonbon.Chips, Maison = maisons[0] },

                new Bonbon { Nom = "Kit Kat", Quantite = 15, Categorie = CategorieBonbon.Chocolat, Maison = maisons[1] },
                new Bonbon { Nom = "Jujubes", Quantite = 30, Categorie = CategorieBonbon.Gommes, Maison = maisons[1] },
                new Bonbon { Nom = "Bonbons à la menthe", Quantite = 25, Categorie = CategorieBonbon.BonbonsDurs, Maison = maisons[1] },

                new Bonbon { Nom = "Oursons en gélatine", Quantite = 40, Categorie = CategorieBonbon.Gommes, Maison = maisons[2] },
                new Bonbon { Nom = "Smarties", Quantite = 18, Categorie = CategorieBonbon.Chocolat, Maison = maisons[2] },
                new Bonbon { Nom = "Tire Sainte-Catherine", Quantite = 10, Categorie = CategorieBonbon.Autre, Maison = maisons[2] },

                new Bonbon { Nom = "Jolly Rancher", Quantite = 22, Categorie = CategorieBonbon.BonbonsDurs, Maison = maisons[3] },
                new Bonbon { Nom = "Chips BBQ", Quantite = 6, Categorie = CategorieBonbon.Chips, Maison = maisons[3] },
                new Bonbon { Nom = "Réglisse rouge", Quantite = 16, Categorie = CategorieBonbon.Sucreries, Maison = maisons[3] }
            };

            _context.Bonbons.AddRange(bonbons);
            _context.SaveChanges();

            List<Visite> visites = new List<Visite>
            {
                new Visite { Enfant = enfants[0], Maison = maisons[0], DateVisite = DateTime.Now.AddMinutes(-30) },
                new Visite { Enfant = enfants[0], Maison = maisons[1], DateVisite = DateTime.Now.AddMinutes(-20) },
                new Visite { Enfant = enfants[0], Maison = maisons[3], DateVisite = DateTime.Now.AddMinutes(-10) },

                new Visite { Enfant = enfants[1], Maison = maisons[1], DateVisite = DateTime.Now.AddMinutes(-25) },
                new Visite { Enfant = enfants[1], Maison = maisons[2], DateVisite = DateTime.Now.AddMinutes(-5) },

                new Visite { Enfant = enfants[2], Maison = maisons[0], DateVisite = DateTime.Now.AddMinutes(-50) },
                new Visite { Enfant = enfants[2], Maison = maisons[1], DateVisite = DateTime.Now.AddMinutes(-40) },
                new Visite { Enfant = enfants[2], Maison = maisons[2], DateVisite = DateTime.Now.AddMinutes(-30) },
                new Visite { Enfant = enfants[2], Maison = maisons[3], DateVisite = DateTime.Now.AddMinutes(-15) }
            };

            _context.Visites.AddRange(visites);
            _context.SaveChanges();
        }
    }
}
