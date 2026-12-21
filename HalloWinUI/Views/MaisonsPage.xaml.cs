using HalloWinUI.Data;
using HalloWinUI.Data.Data;
using HalloWinUI.ViewModels;
using HalloWinUI.ViewModels.Pages;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using System;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace HalloWinUI.Views
{
    public sealed partial class MaisonsPage : Page
    {
        private readonly HalloWinUIDbContext _context;

        public MainMaisonsViewModel ViewModel { get; }

        public MaisonsPage()
        {
            _context = new HalloWinUIDbContext();
            // Les deux DataProviders partagent le même contexte (la même connexion à la base)
            ViewModel = new MainMaisonsViewModel(new MaisonDataProvider(_context), new BonbonDataProvider(_context));

            InitializeComponent();
        }

        // Appelée à chaque arrivée sur la page, y compris au retour de la page de modification
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            ViewModel.ChargerMaisons();
        }

        // Fin de vie de l'écran : on libère le contexte
        protected override void OnNavigatedFrom(NavigationEventArgs e)
        {
            base.OnNavigatedFrom(e);
            _context.Dispose();
        }

        private void btnAjouterMaison_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.AjouterMaison();
        }

        private async void btnSupprimer_Click(object sender, RoutedEventArgs e)
        {
            if (ViewModel.MaisonSelectionnee is null)
            {
                return;
            }

            // Q7 : on demande une confirmation avant de supprimer
            ContentDialog dialogue = new ContentDialog
            {
                Title = "Supprimer la maison",
                Content = $"Voulez-vous vraiment supprimer la maison « {ViewModel.MaisonSelectionnee.Adresse} » ? Ses bonbons seront aussi supprimés.",
                PrimaryButtonText = "Supprimer",
                CloseButtonText = "Annuler",
                DefaultButton = ContentDialogButton.Close,   // Annuler par défaut : on évite une suppression par erreur
                XamlRoot = this.XamlRoot                     // Obligatoire en WinUI 3 pour afficher le dialogue
            };

            ContentDialogResult resultat = await dialogue.ShowAsync();

            // On supprime seulement si l'utilisateur a cliqué sur « Supprimer » (bouton principal)
            if (resultat == ContentDialogResult.Primary)
            {
                ViewModel.SupprimerMaison();
            }
        }

        private void chkSignaler_Click(object sender, RoutedEventArgs e)
        {
            // La case est dans la carte : son DataContext est la maison de cette carte
            if (sender is CheckBox caseACocher && caseACocher.DataContext is MaisonViewModel maison)
            {
                ViewModel.EnregistrerSignalement(maison);
            }
        }

        private void btnModifier_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button bouton && bouton.DataContext is MaisonViewModel maison)
            {
                Frame.Navigate(typeof(ModifierMaisonPage), maison);
            }
        }

        private void btnVoirBonbons_Click(object sender, RoutedEventArgs e)
        {
            // Q10 : le bouton est dans la carte, son DataContext est la maison de cette carte.
            //       On envoie la maison en paramètre à la page des bonbons.
            if (sender is Button bouton && bouton.DataContext is MaisonViewModel maison)
            {
                Frame.Navigate(typeof(BonbonsMaisonPage), maison);
            }
        }
    }
}
