using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using PresentationApp.Core.Models;
using PresentationApp.UI.ViewModels;

namespace PresentationApp.UI.Views;

// Glisser-déposer pour réordonner les diapositives, et clic droit qui sélectionne
// la diapositive avant d'ouvrir le menu. Partagé par le panneau des miniatures
// et par la trieuse. Les actions elles-mêmes sont faites par SlideListViewModel.
public sealed class GlisserDeposerDiapositives
{
    private readonly ListBox _liste;
    private Point _pointDepart;
    private Slide? _diapositiveCliquee;

    public GlisserDeposerDiapositives(ListBox liste)
    {
        _liste = liste;
        _liste.AllowDrop = true;
        _liste.PreviewMouseLeftButtonDown += Liste_PreviewMouseLeftButtonDown;
        _liste.PreviewMouseMove += Liste_PreviewMouseMove;
        _liste.PreviewMouseRightButtonDown += Liste_PreviewMouseRightButtonDown;
        _liste.DragOver += Liste_DragOver;
        _liste.Drop += Liste_Drop;
    }

    private SlideListViewModel? ViewModel => _liste.DataContext as SlideListViewModel;

    private void Liste_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        _pointDepart = e.GetPosition(null);
        _diapositiveCliquee = TrouverDiapositive(e.OriginalSource as DependencyObject);
    }

    private void Liste_PreviewMouseMove(object sender, MouseEventArgs e)
    {
        if (e.LeftButton != MouseButtonState.Pressed || _diapositiveCliquee == null)
            return;

        // On ne commence le glisser qu'après un petit déplacement (sinon c'est un simple clic)
        Vector ecart = _pointDepart - e.GetPosition(null);
        if (Math.Abs(ecart.X) < SystemParameters.MinimumHorizontalDragDistance &&
            Math.Abs(ecart.Y) < SystemParameters.MinimumVerticalDragDistance)
            return;

        Slide glissee = _diapositiveCliquee;
        _diapositiveCliquee = null;
        DragDrop.DoDragDrop(_liste, glissee, DragDropEffects.Move);
    }

    private void Liste_DragOver(object sender, DragEventArgs e)
    {
        e.Effects = e.Data.GetDataPresent(typeof(Slide)) ? DragDropEffects.Move : DragDropEffects.None;
        e.Handled = true;
    }

    private void Liste_Drop(object sender, DragEventArgs e)
    {
        if (ViewModel == null || e.Data.GetData(typeof(Slide)) is not Slide glissee)
            return;

        int depart = ViewModel.Slides.IndexOf(glissee);

        // Lâchée sur une miniature : elle prend sa place. Lâchée dans le vide : elle va à la fin.
        Slide? cible = TrouverDiapositive(e.OriginalSource as DependencyObject);
        int arrivee = cible != null ? ViewModel.Slides.IndexOf(cible) : ViewModel.Slides.Count - 1;

        ViewModel.DeplacerDiapositive(depart, arrivee);
    }

    private void Liste_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
    {
        Slide? diapositive = TrouverDiapositive(e.OriginalSource as DependencyObject);
        if (diapositive != null && ViewModel != null)
            ViewModel.SelectedSlide = diapositive;
    }

    // Remonte depuis l'élément cliqué jusqu'à la ligne de la liste (ListBoxItem)
    public static Slide? TrouverDiapositive(DependencyObject? element)
    {
        while (element != null && element is not ListBoxItem)
        {
            element = element is Visual
                ? VisualTreeHelper.GetParent(element)
                : LogicalTreeHelper.GetParent(element);
        }

        return (element as ListBoxItem)?.DataContext as Slide;
    }
}
