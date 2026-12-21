using HalloWinUI.Data;
using HalloWinUI.Data.Data;
using HalloWinUI.Data.Models;
using HalloWinUI.Data.Models.EnumPersonnalises;
using Microsoft.EntityFrameworkCore;

namespace HalloWinUI.Tests.DataProvidersTests
{
    public class BonbonDataProviderTests
    {
        /// <summary>
        /// Permet de créer un contexte de base de données en mémoire pour les tests.
        /// Créez ensuite votre fournisseur de données avec ce contexte.
        /// </summary>
        /// <returns>Le contexte de base de données en mémoire.</returns>
        private HalloWinUIDbContext CreerContexte()
        {
            DbContextOptions<HalloWinUIDbContext> options = new DbContextOptionsBuilder<HalloWinUIDbContext>()
                .UseSqlite("DataSource=:memory:")
                .Options;

            HalloWinUIDbContext context = new HalloWinUIDbContext(options);
            context.Database.OpenConnection();
            context.Database.EnsureCreated();

            return context;
        }

        /// <summary>
        /// Crée une maison valide et l'enregistre dans la base en mémoire.
        /// Un bonbon a besoin d'une maison (clé étrangère MaisonId obligatoire).
        /// </summary>
        private Maison CreerMaison(HalloWinUIDbContext context)
        {
            Maison maison = new Maison
            {
                Adresse = "123 Rue des Fantômes",
                CodePostal = "H2X 1Y7",
                Ville = "Montréal",
                EstSignalee = false
            };

            context.Maisons.Add(maison);
            context.SaveChanges();   // Après SaveChanges, maison.Id est rempli
            return maison;
        }

        [Fact]
        public void GetQuantiteTotaleBonbons_MaisonAvecTroisBonbons_RetourneLaSomme()
        {
            // Préparer : une maison avec 3 bonbons (10 + 20 + 5 = 35),
            //            et une autre maison avec un bonbon qui ne doit PAS être compté
            HalloWinUIDbContext context = CreerContexte();
            BonbonDataProvider dataProvider = new BonbonDataProvider(context);
            Maison maison = CreerMaison(context);
            Maison autreMaison = CreerMaison(context);

            context.Bonbons.AddRange(
                new Bonbon { Nom = "Kit Kat", Quantite = 10, Categorie = CategorieBonbon.Chocolat, MaisonId = maison.Id },
                new Bonbon { Nom = "Jujubes", Quantite = 20, Categorie = CategorieBonbon.Gommes, MaisonId = maison.Id },
                new Bonbon { Nom = "Chips BBQ", Quantite = 5, Categorie = CategorieBonbon.Chips, MaisonId = maison.Id },
                new Bonbon { Nom = "Smarties", Quantite = 100, Categorie = CategorieBonbon.Chocolat, MaisonId = autreMaison.Id });
            context.SaveChanges();

            // Agir
            int total = dataProvider.GetQuantiteTotaleBonbons(maison.Id);

            // Vérifier
            Assert.Equal(35, total);
        }

        [Fact]
        public void GetQuantiteTotaleBonbons_MaisonSansBonbon_RetourneZero()
        {
            // Préparer
            HalloWinUIDbContext context = CreerContexte();
            BonbonDataProvider dataProvider = new BonbonDataProvider(context);
            Maison maison = CreerMaison(context);

            // Agir
            int total = dataProvider.GetQuantiteTotaleBonbons(maison.Id);

            // Vérifier
            Assert.Equal(0, total);
        }

        [Fact]
        public void AjouterBonbon_BonbonValide_BonbonAjouteDansLaBase()
        {
            // Préparer
            HalloWinUIDbContext context = CreerContexte();
            BonbonDataProvider dataProvider = new BonbonDataProvider(context);
            Maison maison = CreerMaison(context);
            Bonbon bonbon = new Bonbon { Nom = "Réglisse rouge", Quantite = 15, Categorie = CategorieBonbon.Sucreries, MaisonId = maison.Id };

            // Agir
            dataProvider.AjouterBonbon(bonbon);

            // Vérifier : on relit le bonbon dans la base avec le context
            Bonbon? bonbonLu = context.Bonbons.Find(bonbon.Id);
            Assert.NotNull(bonbonLu);
            Assert.Equal("Réglisse rouge", bonbonLu.Nom);
            Assert.Equal(15, bonbonLu.Quantite);
            Assert.Equal(maison.Id, bonbonLu.MaisonId);
        }

        [Fact]
        public void ModifierBonbon_BonbonExistant_ValeursModifiees()
        {
            // Préparer : un bonbon existant dans la base
            HalloWinUIDbContext context = CreerContexte();
            BonbonDataProvider dataProvider = new BonbonDataProvider(context);
            Maison maison = CreerMaison(context);
            Bonbon bonbon = new Bonbon { Nom = "Kit Kat", Quantite = 10, Categorie = CategorieBonbon.Chocolat, MaisonId = maison.Id };
            context.Bonbons.Add(bonbon);
            context.SaveChanges();

            // La copie avec les nouvelles valeurs (comme celle du formulaire)
            Bonbon copie = new Bonbon { Id = bonbon.Id, Nom = "Kit Kat géant", Quantite = 42, Categorie = CategorieBonbon.Autre, MaisonId = maison.Id };

            // Agir
            dataProvider.ModifierBonbon(copie);

            // Vérifier
            Bonbon? bonbonLu = context.Bonbons.Find(bonbon.Id);
            Assert.NotNull(bonbonLu);
            Assert.Equal("Kit Kat géant", bonbonLu.Nom);
            Assert.Equal(42, bonbonLu.Quantite);
            Assert.Equal(CategorieBonbon.Autre, bonbonLu.Categorie);
        }

        [Fact]
        public void SupprimerBonbon_BonbonExistant_BonbonSupprimeEtMaisonConservee()
        {
            // Préparer
            HalloWinUIDbContext context = CreerContexte();
            BonbonDataProvider dataProvider = new BonbonDataProvider(context);
            Maison maison = CreerMaison(context);
            Bonbon bonbon = new Bonbon { Nom = "Jujubes", Quantite = 30, Categorie = CategorieBonbon.Gommes, MaisonId = maison.Id };
            context.Bonbons.Add(bonbon);
            context.SaveChanges();

            // Agir
            dataProvider.SupprimerBonbon(bonbon.Id);

            // Vérifier : le bonbon n'existe plus, mais sa maison est toujours là
            Assert.Null(context.Bonbons.Find(bonbon.Id));
            Assert.NotNull(context.Maisons.Find(maison.Id));
        }
    }
}
