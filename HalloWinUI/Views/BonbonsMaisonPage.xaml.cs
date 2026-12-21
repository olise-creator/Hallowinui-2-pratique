using HalloWinUI.Data;
using HalloWinUI.Data.Data;
using HalloWinUI.ViewModels;
using HalloWinUI.ViewModels.Pages;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace HalloWinUI.Views
{
    public sealed partial class BonbonsMaisonPage : Page
    {
        private readonly HalloWinUIDbContext _context;

        public BonbonsMaisonViewModel ViewModel { get; }

        public BonbonsMaisonPage()
        {
            _context = new HalloWinUIDbContext();
            ViewModel = new BonbonsMaisonViewModel(new BonbonDataProvider(_context));

            InitializeComponent();
        }

        // Appelée à chaque arrivée sur la page, y compris au retour du formulaire :
        // au retour (GoBack), e.Parameter contient encore la maison, donc la liste est rechargée.
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is MaisonViewModel maison)
            {
                ViewModel.ChargerDonnees(maison);
            }
        }

        // Fin de vie de l'écran : on libère le contexte
        protected override void OnNavigatedFrom(NavigationEventArgs e)
        {
            base.OnNavigatedFrom(e);
            _context.Dispose();
        }

        private void btnAjouter_Click(object sender, RoutedEventArgs e)
        {
            // Q13 : en ajout, on envoie seulement l'Id de la maison (le nouveau bonbon lui appartiendra)
            if (ViewModel.Maison != null)
            {
                Frame.Navigate(typeof(FormulaireBonbonPage), ViewModel.Maison.Id);
            }
        }

        private void btnModifier_Click(object sender, RoutedEventArgs e)
        {
            // Q13 : en modification, on envoie le bonbon sélectionné (le formulaire en fera une copie)
            if (ViewModel.BonbonSelectionne != null)
            {
                Frame.Navigate(typeof(FormulaireBonbonPage), ViewModel.BonbonSelectionne);
            }
        }

        private async void btnSupprimer_Click(object sender, RoutedEventArgs e)
        {
            if (ViewModel.BonbonSelectionne is null)
            {
                return;
            }

            // Q12 : confirmation avant de supprimer
            ContentDialog dialogue = new ContentDialog
            {
                Title = "Supprimer le bonbon",
                Content = $"Voulez-vous vraiment supprimer le bonbon « {ViewModel.BonbonSelectionne.Nom} » ?",
                PrimaryButtonText = "Supprimer",
                CloseButtonText = "Annuler",
                DefaultButton = ContentDialogButton.Close,
                XamlRoot = this.XamlRoot
            };

            ContentDialogResult resultat = await dialogue.ShowAsync();

            if (resultat == ContentDialogResult.Primary)
            {
                ViewModel.SupprimerBonbon();
            }
        }
    }
}
