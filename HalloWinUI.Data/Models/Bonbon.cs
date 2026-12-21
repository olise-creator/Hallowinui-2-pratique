using HalloWinUI.Data.Models.EnumPersonnalises;

namespace HalloWinUI.Data.Models
{
    public class Bonbon
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public int Quantite { get; set; }
        public CategorieBonbon Categorie { get; set; }

        // Relation avec Maison (un bonbon est proposé par une seule maison)
        public int MaisonId { get; set; }
        public Maison? Maison { get; set; }
    }
}
