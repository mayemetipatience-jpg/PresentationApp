using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using PresentationApp.Core.Models;
using PresentationApp.UI.Canvas;
using PresentationApp.UI.PresentationMode;
using PresentationApp.UI.Slideshow;
using PresentationApp.UI.ViewModels;

namespace PresentationApp.UI.Views;

// Fenêtre du diaporama (Étudiant 5) : plein écran, navigation au clavier,
// mode présentateur (minuterie, diapositive suivante) et pointeur laser.
// Les transitions et animations sont celles de SlideTransitionEngine et
// ElementAnimationEngine (les mêmes que dans SlideshowWindow).
public partial class PresentationWindow : Window
{
    private readonly PresentationModeViewModel _vm;
    private readonly LaserPointer _pointeur;
    private CancellationTokenSource? _animations;
    private bool _navigationEnCours;

    public PresentationWindow(IReadOnlyList<Slide> diapositives, int indexDepart = 0)
    {
        InitializeComponent();

        _vm = new PresentationModeViewModel(diapositives, indexDepart);
        _pointeur = new LaserPointer(calqueLaser);
        DataContext = _vm;

        _vm.PropertyChanged += Vm_PropertyChanged;

        Loaded += async (_, _) =>
        {
            Focus();
            await AfficherAsync();
        };
    }

    // ---------- Affichage ----------

    private async Task AfficherAsync(bool avecTransition = true)
    {
        _animations?.Cancel();
        _animations?.Dispose();
        _animations = new CancellationTokenSource();

        Slide diapositive = _vm.DiapositiveCourante;
        SlideCanvas cible = _vm.ModePresentateur ? canvasPresentateur : canvasDiapositive;

        ReinitialiserCanvas(canvasDiapositive);
        ReinitialiserCanvas(canvasPresentateur);

        cible.DisplaySlide(diapositive);

        // En mode présentation, les éléments ne doivent pas être sélectionnables.
        foreach (UIElement enfant in cible.Children)
            enfant.IsHitTestVisible = false;

        AfficherLaSuivante();

        if (!avecTransition)
            return;

        try
        {
            await SlideTransitionEngine.ExecuterAsync(cible, diapositive.Transition, _animations.Token);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        if (!_animations.IsCancellationRequested)
            _ = ElementAnimationEngine.ExecuterAsync(cible, _animations.Token);
    }

    // Aperçu de la diapositive suivante dans le mode présentateur
    private void AfficherLaSuivante()
    {
        Slide? suivante = _vm.DiapositiveSuivante;
        canvasSuivante.DisplaySlide(suivante);
        canvasSuivante.Visibility = suivante == null ? Visibility.Collapsed : Visibility.Visible;
        txtAucuneSuivante.Visibility = suivante == null ? Visibility.Visible : Visibility.Collapsed;
    }

    // Si une transition est annulée en cours de route, le canevas garde une
    // opacité ou une transformation : on remet le canevas à son état normal.
    private static void ReinitialiserCanvas(SlideCanvas canvas)
    {
        canvas.BeginAnimation(UIElement.OpacityProperty, null);
        canvas.Opacity = 1;
        canvas.RenderTransform = Transform.Identity;
    }

    private void Vm_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(PresentationModeViewModel.ModePresentateur):
                AppliquerModePresentateur();
                break;

            case nameof(PresentationModeViewModel.PointeurLaser):
                if (_vm.PointeurLaser)
                    _pointeur.Activer();
                else
                    _pointeur.Desactiver();
                break;
        }
    }

    private void AppliquerModePresentateur()
    {
        bool presentateur = _vm.ModePresentateur;
        panneauPresentateur.Visibility = presentateur ? Visibility.Visible : Visibility.Collapsed;
        vueDiapositive.Visibility = presentateur ? Visibility.Collapsed : Visibility.Visible;

        // La diapositive est redessinée dans le canevas qui devient visible.
        _ = AfficherAsync(avecTransition: false);
    }

    // ---------- Navigation ----------

    private async Task NaviguerAsync(int delta)
    {
        if (_navigationEnCours)
            return;

        if (!_vm.Naviguer(delta))
        {
            // Après la dernière diapositive, le diaporama se termine.
            if (delta > 0)
                Close();
            return;
        }

        _navigationEnCours = true;
        try
        {
            await AfficherAsync();
        }
        finally
        {
            _navigationEnCours = false;
        }
    }

    private async Task AfficherSiChangeeAsync(bool changee)
    {
        if (!changee || _navigationEnCours)
            return;

        _navigationEnCours = true;
        try
        {
            await AfficherAsync();
        }
        finally
        {
            _navigationEnCours = false;
        }
    }

    // ---------- Touches et souris ----------

    private async void Fenetre_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        bool sansModificateur = Keyboard.Modifiers == ModifierKeys.None;

        switch (e.Key)
        {
            case Key.Escape:
                e.Handled = true;
                Close();
                return;

            case Key.P when sansModificateur:
                e.Handled = true;
                _vm.BasculerModePresentateur();
                return;

            case Key.L when sansModificateur:
                e.Handled = true;
                _vm.BasculerPointeurLaser();
                return;

            case Key.T when sansModificateur:
                e.Handled = true;
                _vm.BasculerMinuterie();
                return;

            case Key.R when sansModificateur:
                e.Handled = true;
                _vm.ReinitialiserMinuterie();
                return;

            case Key.Home:
                e.Handled = true;
                await AfficherSiChangeeAsync(_vm.AllerAuDebut());
                return;

            case Key.End:
                e.Handled = true;
                await AfficherSiChangeeAsync(_vm.AllerALaFin());
                return;

            case Key.Right:
            case Key.Down:
            case Key.Space:
            case Key.Enter:
            case Key.PageDown:
                e.Handled = true;
                await NaviguerAsync(1);
                return;

            case Key.Left:
            case Key.Up:
            case Key.Back:
            case Key.PageUp:
                e.Handled = true;
                await NaviguerAsync(-1);
                return;
        }
    }

    private void Fenetre_MouseMove(object sender, MouseEventArgs e)
    {
        if (_pointeur.Actif)
            _pointeur.Deplacer(e.GetPosition(calqueLaser));
    }

    private async void Fenetre_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        => await NaviguerAsync(1);

    // ---------- Fermeture ----------

    protected override void OnClosed(EventArgs e)
    {
        _vm.Arreter();
        _animations?.Cancel();
        _animations?.Dispose();
        base.OnClosed(e);
    }
}
