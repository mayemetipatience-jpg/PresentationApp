using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using PresentationApp.Core.Models;
using PresentationApp.IO.Export;
using PresentationApp.UI.Canvas;

namespace PresentationApp.UI.Export;

// Export PNG : une image par diapositive, dessinée par le canevas.
// À appeler depuis le thread de l'interface, par exemple depuis un clic de bouton.
public class PngExporter : IExporter
{
    private const int Largeur = 960;
    private const int Hauteur = 540;

    public void Export(Presentation presentation, string dossier)
    {
        Directory.CreateDirectory(dossier);

        int numero = 1;
        foreach (Slide slide in presentation.Slides.OrderBy(s => s.Order))
        {
            string chemin = Path.Combine(dossier, ExportFileNames.SlidePng(numero));
            EnregistrerDiapositive(slide, chemin);
            numero++;
        }
    }

    private static void EnregistrerDiapositive(Slide slide, string chemin)
    {
        var canevas = new SlideCanvas { Width = Largeur, Height = Hauteur };
        canevas.DisplaySlide(slide);

        // Le canevas est affiché un instant dans une fenêtre invisible, hors de l'écran :
        // les graphiques (dessinés à l'événement Loaded) et les zones de texte sont alors prêts.
        var fenetre = new Window
        {
            WindowStyle = WindowStyle.None,
            ShowInTaskbar = false,
            ShowActivated = false,
            Left = -20000,
            Top = -20000,
            SizeToContent = SizeToContent.WidthAndHeight,
            Content = canevas
        };
        fenetre.Show();
        fenetre.Dispatcher.Invoke(() => { }, DispatcherPriority.Loaded);

        // Les poignées de redimensionnement ne font pas partie de la diapositive
        foreach (Thumb poignee in canevas.Children.OfType<Thumb>())
            poignee.Visibility = Visibility.Collapsed;
        canevas.UpdateLayout();

        var image = new RenderTargetBitmap(Largeur, Hauteur, 96, 96, PixelFormats.Pbgra32);
        image.Render(canevas);

        var encodeur = new PngBitmapEncoder();
        encodeur.Frames.Add(BitmapFrame.Create(image));

        fenetre.Close();

        using var fichier = File.Create(chemin);
        encodeur.Save(fichier);
    }
}