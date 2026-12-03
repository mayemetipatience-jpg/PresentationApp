using System.Windows;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace PresentationApp.UI;

// Messages d'information : un bandeau en haut de la zone de travail, qui disparaît seul.
// Il ne bloque pas le travail, contrairement à une boîte de dialogue.
// Les erreurs et les questions (Oui / Non) restent des boîtes de dialogue.
public partial class MainWindow
{
    private static readonly TimeSpan DureeNotification = TimeSpan.FromSeconds(3.5);
    private static readonly Duration DureeFondu = new(TimeSpan.FromMilliseconds(180));

    private DispatcherTimer? _minuterieNotification;

    private void Informer(string message, string titre)
    {
        txtNotificationTitre.Text = titre;
        txtNotification.Text = message;

        notification.Visibility = Visibility.Visible;
        notification.BeginAnimation(OpacityProperty, new DoubleAnimation(1, DureeFondu));

        // Un nouveau message relance le compte à rebours
        _minuterieNotification ??= CreerMinuterie();
        _minuterieNotification.Stop();
        _minuterieNotification.Start();
    }

    private DispatcherTimer CreerMinuterie()
    {
        var minuterie = new DispatcherTimer { Interval = DureeNotification };
        minuterie.Tick += (_, _) =>
        {
            minuterie.Stop();
            var fondu = new DoubleAnimation(0, DureeFondu);
            fondu.Completed += (_, _) =>
            {
                if (!minuterie.IsEnabled)
                    notification.Visibility = Visibility.Collapsed;
            };
            notification.BeginAnimation(OpacityProperty, fondu);
        };
        return minuterie;
    }
}
