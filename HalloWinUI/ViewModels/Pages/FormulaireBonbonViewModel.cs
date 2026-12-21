using HalloWinUI.Data.Data;
using HalloWinUI.Data.Models;
using HalloWinUI.Data.Models.EnumPersonnalises;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HalloWinUI.ViewModels.Pages
{
    /// <summary>
    /// ViewModel du formulaire d'ajout et de modification d'un bonbon (Q13, Q14)
    /// </summary>
    public class FormulaireBonbonViewModel : BaseViewModel
    {
        private readonly IBonbonDataProvider _bonbonDataProvider;

        // Valeurs de l'enum pour le ComboBox des catégories
        public List<CategorieBonbon> Categories { get; } =
            Enum.GetValues(typeof(CategorieBonbon)).Cast<CategorieBonbon>().ToList();

        private BonbonViewModel _bonbonEdit;

        /// <summary>
        /// Le bonbon affiché dans le formulaire.
        /// En modification, c'est une copie : si l'utilisateur annule, le vrai bonbon n'est pas modifié.
        /// </summary>
        public BonbonViewModel BonbonEdit
        {
            get => _bonbonEdit;
            set
            {
                if (_bonbonEdit != value)
                {
                    _bonbonEdit = value;
                    RaisePropertyChanged();
                    RaisePropertyChanged(nameof(TitrePage));
                }
            }
        }

        // Id = 0 : le bonbon n'est pas encore dans la base, donc c'est un ajout
        public string TitrePage => BonbonEdit.Id == 0 ? "Ajouter un bonbon" : "Modifier un bonbon";

        public FormulaireBonbonViewModel(IBonbonDataProvider bonbonDataProvider)
        {
            _bonbonDataProvider = bonbonDataProvider;
            _bonbonEdit = new BonbonViewModel(new Bonbon());
        }

        /// <summary>
        /// Enregistre le bonbon du formulaire : ajout si c'est un nouveau bonbon (Id = 0), modification sinon.
        /// Rien n'est enregistré si un champ est invalide.
        /// </summary>
        /// <returns>Vrai si le bonbon a été enregistré, faux si le formulaire contient des erreurs</returns>
        public bool Enregistrer()
        {
            // Q14 : on revalide tous les champs avant d'enregistrer
            if (!BonbonEdit.ValiderTout())
            {
                return false;
            }

            if (BonbonEdit.Id == 0)
            {
                _bonbonDataProvider.AjouterBonbon(BonbonEdit.Modele);
            }
            else
            {
                _bonbonDataProvider.ModifierBonbon(BonbonEdit.Modele);
            }

            return true;
        }
    }
}
