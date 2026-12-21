using HalloWinUI.Data;
using HalloWinUI.Data.Data;
using HalloWinUI.Data.Models;
using HalloWinUI.ViewModels;
using HalloWinUI.ViewModels.Pages;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace HalloWinUI.Views
{
    public sealed partial class FormulaireBonbonPage : Page
    {
        private readonly HalloWinUIDbContext _context;

        public FormulaireBonbonViewModel ViewModel { get; }

        public FormulaireBonbonPage()
        {
            _context = new HalloWinUIDbContext();
            ViewModel = new FormulaireBonbonViewModel(new BonbonDataProvider(_context));

            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is BonbonViewModel bonbonAModifier)
            {
                // Modification : on travaille sur une COPIE du bonbon.
                // Si l'utilisateur annule, le bonbon affiché dans la liste n'est pas modifié.
                Bonbon copie = new Bonbon
                {
                    Id = bonbonAModifier.Id,
                    Nom = bonbonAModifier.Nom,
                    Quantite = bonbonAModifier.Modele.Quantite,
                    Categorie = bonbonAModifier.Categorie,
                    MaisonId = bonbonAModifier.MaisonId
                };

                ViewModel.BonbonEdit = new BonbonViewModel(copie);
            }
            else if (e.Parameter is int maisonId)
            {
                // Ajout : nouveau bonbon (Id = 0) qui appartient à la maison reçue
                ViewModel.BonbonEdit = new BonbonViewModel(new Bonbon { MaisonId = maisonId });
            }
        }

        // Fin de vie de l'écran : on libère le contexte
        protected override void OnNavigatedFrom(NavigationEventArgs e)
        {
            base.OnNavigatedFrom(e);
            _context.Dispose();
        }

        private void btnEnregistrer_Click(object sender, RoutedEventArgs e)
        {
            // Si le formulaire est invalide, on reste sur la page : les erreurs sont affichées sous les champs
            if (ViewModel.Enregistrer())
            {
                Frame.GoBack();
            }
        }

        private void btnAnnuler_Click(object sender, RoutedEventArgs e)
        {
            // Rien n'est enregistré : on revient simplement à la liste
            Frame.GoBack();
        }
    }
}
