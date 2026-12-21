using HalloWinUI.Data.Models;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace HalloWinUI.ViewModels
{
    public class MaisonViewModel : ValidableViewModel
    {
        private readonly Maison _maison;

        public MaisonViewModel(Maison maison)
        {
            _maison = maison;

            // Q4 : on crée la liste d'erreurs de chaque champ dès le départ.
            //      Comme ça, GetErrors (utilisé par l'affichage) retourne toujours la même liste,
            //      et les messages apparaissent dès qu'une erreur y est ajoutée.
            _errors.Add(nameof(Adresse), new ObservableCollection<ValidationResult>());
            _errors.Add(nameof(CodePostal), new ObservableCollection<ValidationResult>());
            _errors.Add(nameof(Ville), new ObservableCollection<ValidationResult>());
        }

        public int Id => _maison.Id;

        /// <summary>
        /// La vraie maison (le modèle) cachée derrière ce ViewModel : c'est elle qu'on envoie au DataProvider
        /// </summary>
        public Maison Modele => _maison;

        /// <summary>
        /// Valide tous les champs d'un coup (utile si l'utilisateur clique sur Ajouter sans avoir touché à un champ)
        /// </summary>
        /// <returns>Vrai si tous les champs sont valides</returns>
        public bool ValiderTout()
        {
            Validate(Adresse, nameof(Adresse));
            Validate(CodePostal, nameof(CodePostal));
            Validate(Ville, nameof(Ville));
            return EstValide;
        }

        // Q4 : les attributs décrivent les règles; Validate(value) les vérifie à chaque changement
        [Required(ErrorMessage = "L'adresse est obligatoire.")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "L'adresse doit contenir entre 5 et 100 caractères.")]
        public string Adresse
        {
            get => _maison.Adresse;
            set
            {
                if (_maison.Adresse != value)
                {
                    _maison.Adresse = value;
                    Validate(value);
                    RaisePropertyChanged();
                }
            }
        }

        // Format québécois : lettre (G, H ou J), chiffre, lettre, espace, chiffre, lettre, chiffre. Ex. : H2X 1Y7
        [Required(ErrorMessage = "Le code postal est obligatoire.")]
        [RegularExpression(@"^[GHJghj]\d[A-Za-z] \d[A-Za-z]\d$", ErrorMessage = "Le code postal doit respecter le format québécois (ex. : H2X 1Y7).")]
        public string CodePostal
        {
            get => _maison.CodePostal;
            set
            {
                if (_maison.CodePostal != value)
                {
                    _maison.CodePostal = value;
                    Validate(value);
                    RaisePropertyChanged();
                }
            }
        }

        [Required(ErrorMessage = "La ville est obligatoire.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "La ville doit contenir entre 2 et 50 caractères.")]
        public string Ville
        {
            get => _maison.Ville;
            set
            {
                if (_maison.Ville != value)
                {
                    _maison.Ville = value;
                    Validate(value);
                    RaisePropertyChanged();
                }
            }
        }

        public bool EstSignalee
        {
            get => _maison.EstSignalee;
            set
            {
                if (_maison.EstSignalee != value)
                {
                    _maison.EstSignalee = value;
                    RaisePropertyChanged();
                    RaisePropertyChanged(nameof(StatutTexte));
                    RaisePropertyChanged(nameof(StatutCouleur));
                }
            }
        }

        // Propriétés calculées

        public string StatutTexte => _maison.EstSignalee ? "Signalée" : "Sécuritaire";

        /// <summary>
        /// Couleurs foncées : contraste d'au moins 4,5:1 sur un fond clair
        /// </summary>
        public string StatutCouleur => _maison.EstSignalee ? "#C42B1C" : "#0F7B0F";

        private int _quantiteTotaleBonbons;

        /// <summary>
        /// Q11 : quantité totale de bonbons de la maison (affichée sur la carte).
        /// Elle n'est pas dans la table Maison : elle est calculée par le BonbonDataProvider
        /// et remplie par MainMaisonsViewModel au chargement des maisons.
        /// </summary>
        public int QuantiteTotaleBonbons
        {
            get => _quantiteTotaleBonbons;
            set
            {
                if (_quantiteTotaleBonbons != value)
                {
                    _quantiteTotaleBonbons = value;
                    RaisePropertyChanged();
                    RaisePropertyChanged(nameof(QuantiteTotaleTexte));
                }
            }
        }

        public string QuantiteTotaleTexte => $"{QuantiteTotaleBonbons} bonbon(s) au total";
    }
}
