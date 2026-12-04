using System.Windows;
using System.Windows.Controls;
using PresentationApp.Core.Models;
using PresentationApp.Core.Services;

namespace PresentationApp.UI.Views;

// Fenêtre de l'assistant de structure (Étudiant 5).
// Elle ne modifie rien elle-même : elle renvoie les diapositives créées à
// MainWindow, qui les ajoute avec l'historique (Ctrl+Z les retire).
public partial class AssistantStructureWindow : Window
{
    private const string ExempleDePlan =
        "Application de présentation\n" +
        "- Objectif du projet\n" +
        "- Équipe de 5 étudiants\n" +
        "\n" +
        "Démonstration\n" +
        "- Créer une diapositive\n" +
        "- Ajouter un texte, une forme, une image\n" +
        "- Lancer le diaporama\n" +
        "\n" +
        "Conclusion\n" +
        "- Questions";

    public AssistantStructureWindow()
    {
        InitializeComponent();
        MettreAJourApercu();
    }

    // Diapositives lues dans le plan ; lues par MainWindow si on valide.
    public IReadOnlyList<Slide> Diapositives { get; private set; } = Array.Empty<Slide>();

    private void TxtPlan_TextChanged(object sender, TextChangedEventArgs e)
        => MettreAJourApercu();

    private void MettreAJourApercu()
    {
        int nombre = StructureAssistant.Analyser(txtPlan.Text).Count;

        txtApercu.Text = nombre switch
        {
            0 => "Le plan est vide : ajoutez au moins un titre.",
            1 => "1 diapositive sera ajoutée après la diapositive sélectionnée.",
            _ => $"{nombre} diapositives seront ajoutées après la diapositive sélectionnée."
        };

        btnGenerer.IsEnabled = nombre > 0;
    }

    private void BtnExemple_Click(object sender, RoutedEventArgs e)
        => txtPlan.Text = ExempleDePlan;

    private void BtnGenerer_Click(object sender, RoutedEventArgs e)
    {
        Diapositives = StructureAssistant.CreerDiapositives(txtPlan.Text);
        if (Diapositives.Count == 0)
        {
            MettreAJourApercu();
            return;
        }

        DialogResult = true;
    }

    private void BtnAnnuler_Click(object sender, RoutedEventArgs e)
        => DialogResult = false;
}
