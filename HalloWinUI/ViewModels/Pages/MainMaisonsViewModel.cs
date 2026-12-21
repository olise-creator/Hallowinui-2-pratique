using HalloWinUI.Data.Data;
using HalloWinUI.Data.Models;
using HalloWinUI.Data.Models.EnumPersonnalises;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace HalloWinUI.ViewModels.Pages
{
    public class MainMaisonsViewModel : BaseViewModel
    {
        private readonly IMaisonDataProvider _maisonDataProvider;
        private readonly IBonbonDataProvider _bonbonDataProvider;

        public ObservableCollection<MaisonViewModel> Maisons { get; } = new ObservableCollection<MaisonViewModel>();

        // Valeurs de l'enum pour le ComboBox du filtre
        public List<FiltreMaisonStatut> FiltresDisponibles { get; } =
            Enum.GetValues(typeof(FiltreMaisonStatut)).Cast<FiltreMaisonStatut>().ToList();

        private FiltreMaisonStatut _filtreStatut = FiltreMaisonStatut.Toutes;
        public FiltreMaisonStatut FiltreStatut
        {
            get => _filtreStatut;
            set
            {
                if (_filtreStatut != value)
                {
                    _filtreStatut = value;
                    RaisePropertyChanged();
                    ChargerMaisons();
                }
            }
        }

        private MaisonViewModel _nouvelleMaison;

        /// <summary>
        /// La maison du formulaire d'ajout
        /// </summary>
        public MaisonViewModel NouvelleMaison
        {
            get => _nouvelleMaison;
            set
            {
                if (_nouvelleMaison != value)
                {
                    _nouvelleMaison = value;
                    RaisePropertyChanged();
                }
            }
        }

        private MaisonViewModel? _maisonSelectionnee;
        public MaisonViewModel? MaisonSelectionnee
        {
            get => _maisonSelectionnee;
            set
            {
                if (_maisonSelectionnee != value)
                {
                    _maisonSelectionnee = value;
                    RaisePropertyChanged();
                }
            }
        }

        public MainMaisonsViewModel(IMaisonDataProvider maisonDataProvider, IBonbonDataProvider bonbonDataProvider)
        {
            _maisonDataProvider = maisonDataProvider;
            _bonbonDataProvider = bonbonDataProvider;
            _nouvelleMaison = new MaisonViewModel(new Maison());
        }

        public void ChargerMaisons()
        {
            Maisons.Clear();
            List<Maison> maisons = _maisonDataProvider.GetMaisons(FiltreStatut);

            foreach (Maison maison in maisons)
            {
                // Q11 : on calcule le total de bonbons de chaque maison pour l'afficher sur sa carte
                MaisonViewModel maisonVM = new MaisonViewModel(maison);
                maisonVM.QuantiteTotaleBonbons = _bonbonDataProvider.GetQuantiteTotaleBonbons(maison.Id);
                Maisons.Add(maisonVM);
            }
        }

        /// <summary>
        /// Ajoute la maison du formulaire, seulement si tous ses champs sont valides.
        /// Après l'ajout, le formulaire est vidé et la liste est rechargée.
        /// </summary>
        /// <returns>Vrai si la maison a été ajoutée, faux si le formulaire contient des erreurs</returns>
        public bool AjouterMaison()
        {
            // Q5 : si un seul champ est invalide, on n'ajoute rien (les messages restent affichés)
            if (!NouvelleMaison.ValiderTout())
            {
                return false;
            }

            _maisonDataProvider.AjouterMaison(NouvelleMaison.Modele);

            // Q5 : on vide le formulaire en le remplaçant par une maison neuve.
            //      Le RaisePropertyChanged de NouvelleMaison met à jour les champs (x:Bind).
            NouvelleMaison = new MaisonViewModel(new Maison());

            ChargerMaisons();
            return true;
        }

        /// <summary>
        /// Supprime la maison sélectionnée (et ses bonbons, par cascade), puis recharge la liste
        /// </summary>
        public void SupprimerMaison()
        {
            // Q7 : la confirmation est faite dans la page (ContentDialog) avant d'appeler cette méthode
            if (MaisonSelectionnee == null)
            {
                return;
            }

            _maisonDataProvider.SupprimerMaison(MaisonSelectionnee.Id);
            MaisonSelectionnee = null;
            ChargerMaisons();
        }

        /// <summary>
        /// Enregistre dans la base de données le statut signalé (ou non) d'une maison
        /// </summary>
        /// <param name="maison">La maison dont la case Signaler a été cochée ou décochée</param>
        public void EnregistrerSignalement(MaisonViewModel maison)
        {
            // Q9 : le binding TwoWay a déjà changé maison.EstSignalee; on l'enregistre dans la base
            _maisonDataProvider.MettreAJourSignalement(maison.Id, maison.EstSignalee);

            // Si un filtre est actif, la maison ne correspond peut-être plus au filtre : on recharge la liste
            if (FiltreStatut != FiltreMaisonStatut.Toutes)
            {
                ChargerMaisons();
            }
        }
    }
}
