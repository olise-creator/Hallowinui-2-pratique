using HalloWinUI.Data.Models;
using HalloWinUI.Data.Models.EnumPersonnalises;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace HalloWinUI.ViewModels
{
    /// <summary>
    /// ViewModel d'un bonbon : utilisé dans la liste des bonbons et dans le formulaire (avec validations)
    /// </summary>
    public class BonbonViewModel : ValidableViewModel
    {
        private readonly Bonbon _bonbon;

        public BonbonViewModel(Bonbon bonbon)
        {
            _bonbon = bonbon;
            _quantite = bonbon.Quantite;

            // Q14 : listes d'erreurs créées dès le départ (même raison que pour MaisonViewModel)
            _errors.Add(nameof(Nom), new ObservableCollection<ValidationResult>());
            _errors.Add(nameof(Quantite), new ObservableCollection<ValidationResult>());
        }

        public int Id => _bonbon.Id;

        public int MaisonId => _bonbon.MaisonId;

        /// <summary>
        /// Le vrai bonbon (le modèle) : c'est lui qu'on envoie au DataProvider
        /// </summary>
        public Bonbon Modele => _bonbon;

        // Q14 : 3 à 50 caractères, sans les caractères spéciaux {}<>[]#*@
        //       La regex [^...] veut dire « n'importe quel caractère SAUF ceux-ci ».
        [Required(ErrorMessage = "Le nom du bonbon est obligatoire.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Le nom doit contenir entre 3 et 50 caractères.")]
        [RegularExpression(@"^[^{}<>\[\]#*@]*$", ErrorMessage = "Le nom ne doit pas contenir les caractères suivants : {}<>[]#*@")]
        public string Nom
        {
            get => _bonbon.Nom;
            set
            {
                if (_bonbon.Nom != value)
                {
                    _bonbon.Nom = value;
                    Validate(value);
                    RaisePropertyChanged();
                }
            }
        }

        // La quantité telle que saisie dans le formulaire (peut être NaN si le champ est vide)
        private double _quantite;

        /// <summary>
        /// Q14 : quantité entre 1 et 500.
        /// Elle est de type double parce que le NumberBox du formulaire travaille avec des double.
        /// Un NumberBox vide donne NaN (« pas un nombre ») : Range le considère invalide.
        /// </summary>
        [Range(1, 500, ErrorMessage = "La quantité doit être entre 1 et 500.")]
        public double Quantite
        {
            get => _quantite;
            set
            {
                // Equals (et non !=) : avec !=, NaN n'est jamais égal à lui-même
                if (!_quantite.Equals(value))
                {
                    _quantite = value;

                    // On copie dans le modèle seulement un vrai nombre (arrondi à l'entier)
                    if (!double.IsNaN(value))
                    {
                        _bonbon.Quantite = (int)Math.Round(value);
                    }

                    Validate(value);
                    RaisePropertyChanged();
                }
            }
        }

        public CategorieBonbon Categorie
        {
            get => _bonbon.Categorie;
            set
            {
                if (_bonbon.Categorie != value)
                {
                    _bonbon.Categorie = value;
                    RaisePropertyChanged();
                }
            }
        }

        /// <summary>
        /// Valide tous les champs d'un coup (utile si l'utilisateur clique sur Enregistrer sans avoir touché à un champ)
        /// </summary>
        /// <returns>Vrai si tous les champs sont valides</returns>
        public bool ValiderTout()
        {
            Validate(Nom, nameof(Nom));
            Validate(Quantite, nameof(Quantite));
            return EstValide;
        }
    }
}
