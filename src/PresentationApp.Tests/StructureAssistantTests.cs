using PresentationApp.Core.Models;
using PresentationApp.Core.Services;
using Xunit;

namespace PresentationApp.Tests;

public class StructureAssistantTests
{
    [Fact]
    public void Analyser_PlanVide_RetourneAucuneDiapositive()
    {
        Assert.Empty(StructureAssistant.Analyser(null));
        Assert.Empty(StructureAssistant.Analyser("   \n\t\n"));
    }

    [Fact]
    public void Analyser_UneLigneEstUnTitre()
    {
        var plan = StructureAssistant.Analyser("Introduction\nConclusion");

        Assert.Equal(2, plan.Count);
        Assert.Equal("Introduction", plan[0].Titre);
        Assert.Empty(plan[0].Points);
        Assert.Equal("Conclusion", plan[1].Titre);
        Assert.Empty(plan[1].Points);
    }

    [Fact]
    public void Analyser_LesPucesVontSurLaDiapositivePrecedente()
    {
        var plan = StructureAssistant.Analyser(
            "Objectifs\n- Apprendre\n- Progresser\nSuite\n* Fin");

        Assert.Equal(2, plan.Count);
        Assert.Equal(new[] { "Apprendre", "Progresser" }, plan[0].Points);
        Assert.Equal("Suite", plan[1].Titre);
        Assert.Equal(new[] { "Fin" }, plan[1].Points);
    }

    [Fact]
    public void Analyser_PlanQuiCommenceParDesPuces_CreeUneDiapositiveSansTitre()
    {
        var plan = StructureAssistant.Analyser("- Premier point\nTitre");

        Assert.Equal(2, plan.Count);
        Assert.Null(plan[0].Titre);
        Assert.Equal(new[] { "Premier point" }, plan[0].Points);
        Assert.Equal("Titre", plan[1].Titre);
    }

    [Fact]
    public void Analyser_SupprimeLesMarqueursDeTitreEtDePoint()
    {
        var plan = StructureAssistant.Analyser("## Partie 1\n• Point\n### Sous-point");

        DiapositivePlan diapositive = Assert.Single(plan);
        Assert.Equal("Partie 1", diapositive.Titre);
        Assert.Equal(new[] { "Point", "Sous-point" }, diapositive.Points);
    }

    [Fact]
    public void Analyser_LesLignesVidesSontIgnorees()
    {
        var plan = StructureAssistant.Analyser("\n\nTitre\n\n- Point\n\n");

        DiapositivePlan diapositive = Assert.Single(plan);
        Assert.Equal("Titre", diapositive.Titre);
        Assert.Equal(new[] { "Point" }, diapositive.Points);
    }

    [Fact]
    public void CreerDiapositives_GenereLeTitreEtLesPoints()
    {
        var diapositives = StructureAssistant.CreerDiapositives("Résumé\n- Objectif\n- Équipe");

        Slide diapositive = Assert.Single(diapositives);
        Assert.Equal(2, diapositive.Elements.Count);

        var titre = Assert.IsType<TextElement>(diapositive.Elements[0]);
        Assert.Equal("Résumé", titre.Text);
        Assert.True(titre.Style.IsBold);
        Assert.Equal(32, titre.Style.FontSize);

        var contenu = Assert.IsType<TextElement>(diapositive.Elements[1]);
        Assert.StartsWith("• ", contenu.Text);
        Assert.Contains("Objectif", contenu.Text);
        Assert.Contains("Équipe", contenu.Text);
        Assert.Equal(20, contenu.Style.FontSize);

        // Les éléments restent dans la diapositive de 960 x 540.
        Assert.True(titre.X >= 0 && titre.X + titre.Width <= 960);
        Assert.True(contenu.Y + contenu.Height <= 540);
    }

    [Fact]
    public void CreerDiapositive_SansTitre_NajoutePasDeTitre()
    {
        Slide diapositive = StructureAssistant.CreerDiapositive(
            new DiapositivePlan(null, new[] { "Point" }));

        var contenu = Assert.IsType<TextElement>(Assert.Single(diapositive.Elements));
        Assert.Equal("• Point", contenu.Text);
    }

    [Fact]
    public void CreerDiapositives_PlanVide_RetourneListeVide()
        => Assert.Empty(StructureAssistant.CreerDiapositives(""));
}
