using HalloWinUI.Data.Data;
using HalloWinUI.Data.Models;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace HalloWinUI.ViewModels.Pages
{
    /// <summary>
    /// ViewModel de la page qui affiche les bonbons d'une maison (Q10, Q12)
    /// </summary>
    public class BonbonsMaisonViewModel : BaseViewModel
    {
        private readonly IBonbonDataProvider _bonbonDataProvider;

        public ObservableCollection<BonbonViewModel> Bonbons { get; } = new ObservableCollection<BonbonViewModel>();

        private MaisonViewModel? _maison;

        /// <summary>
        /// La maison dont on affiche les bonbons (reçue de la page des maisons)
        /// </summary>
        public MaisonViewModel? Maison
        {
            get => _maison;
            set
            {
                if (_maison != value)
                {
                    _maison = value;
                    RaisePropertyChanged();
                    RaisePropertyChanged(nameof(TitrePage));
                }
            }
        }

        public string TitrePage => Maison == null ? "Bonbons" : $"Bonbons de la maison {Maison.Adresse}";

        private BonbonViewModel? _bonbonSelectionne;
        public BonbonViewModel? BonbonSelectionne
        {
            get => _bonbonSelectionne;
            set
            {
                if (_bonbonSelectionne != value)
                {
                    _bonbonSelectionne = value;
                    RaisePropertyChanged();
                    RaisePropertyChanged(nameof(PeutModifierOuSupprimer));
                }
            }
        }

        // Les boutons Modifier et Supprimer sont actifs seulement si un bonbon est sélectionné
        public bool PeutModifierOuSupprimer => BonbonSelectionne != null;

        private int _quantiteTotale;

        /// <summary>
        /// Quantité totale de bonbons de la maison, mise à jour après chaque suppression (Q12)
        /// </summary>
        public int QuantiteTotale
        {
            get => _quantiteTotale;
            set
            {
                if (_quantiteTotale != value)
                {
                    _quantiteTotale = value;
                    RaisePropertyChanged();
                    RaisePropertyChanged(nameof(QuantiteTotaleTexte));
                }
            }
        }

        public string QuantiteTotaleTexte => $"Quantité totale : {QuantiteTotale} bonbon(s)";

        public BonbonsMaisonViewModel(IBonbonDataProvider bonbonDataProvider)
        {
            _bonbonDataProvider = bonbonDataProvider;
        }

        /// <summary>
        /// Charge les bonbons de la maison et recalcule la quantité totale
        /// </summary>
        /// <param name="maison">La maison dont on veut afficher les bonbons</param>
        public void ChargerDonnees(MaisonViewModel maison)
        {
            Maison = maison;
            ChargerBonbons();
        }

        private void ChargerBonbons()
        {
            if (Maison == null)
            {
                return;
            }

            Bonbons.Clear();
            List<Bonbon> bonbons = _bonbonDataProvider.GetBonbonsParMaison(Maison.Id);

            foreach (Bonbon bonbon in bonbons)
            {
                Bonbons.Add(new BonbonViewModel(bonbon));
            }

            // On recalcule le total avec la base de données, pour qu'il soit toujours à jour
            QuantiteTotale = _bonbonDataProvider.GetQuantiteTotaleBonbons(Maison.Id);
        }

        /// <summary>
        /// Supprime le bonbon sélectionné de la base de données et de la liste,
        /// puis met à jour la quantité totale de la maison
        /// </summary>
        public void SupprimerBonbon()
        {
            // Q12 : la confirmation est faite dans la page avant d'appeler cette méthode
            if (BonbonSelectionne == null)
            {
                return;
            }

            _bonbonDataProvider.SupprimerBonbon(BonbonSelectionne.Id);

            // Le bonbon disparaît de l'interface : on recharge la liste et le total
            BonbonSelectionne = null;
            ChargerBonbons();
        }
    }
}
