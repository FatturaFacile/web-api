// <copyright file="RecruitingTexts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The built-in texts of the pipeline stages, the careers confirmation and the job sections, by language.</summary>
public static class RecruitingTexts
{
    private static readonly Dictionary<string, Dictionary<string, string>> StageLabels = new(StringComparer.Ordinal)
    {
        ["it"] = new(StringComparer.Ordinal)
        {
            [ApplicationStages.Applied] = "Candidatura ricevuta",
            [ApplicationStages.HrScreening] = "Screening HR",
            [ApplicationStages.TechnicalInterview] = "Colloquio tecnico",
            [ApplicationStages.ManagerInterview] = "Colloquio con il responsabile",
            [ApplicationStages.OfferExtended] = "Offerta inviata",
            [ApplicationStages.Hired] = "Assunto",
            [ApplicationStages.Rejected] = "Non selezionato",
        },
        ["de"] = new(StringComparer.Ordinal)
        {
            [ApplicationStages.Applied] = "Bewerbung eingegangen",
            [ApplicationStages.HrScreening] = "HR-Screening",
            [ApplicationStages.TechnicalInterview] = "Fachgespräch",
            [ApplicationStages.ManagerInterview] = "Gespräch mit der Führungskraft",
            [ApplicationStages.OfferExtended] = "Angebot versendet",
            [ApplicationStages.Hired] = "Eingestellt",
            [ApplicationStages.Rejected] = "Abgesagt",
        },
        ["fr"] = new(StringComparer.Ordinal)
        {
            [ApplicationStages.Applied] = "Candidature reçue",
            [ApplicationStages.HrScreening] = "Présélection RH",
            [ApplicationStages.TechnicalInterview] = "Entretien technique",
            [ApplicationStages.ManagerInterview] = "Entretien avec le responsable",
            [ApplicationStages.OfferExtended] = "Offre envoyée",
            [ApplicationStages.Hired] = "Embauché",
            [ApplicationStages.Rejected] = "Non retenu",
        },
        ["en"] = new(StringComparer.Ordinal)
        {
            [ApplicationStages.Applied] = "Applied",
            [ApplicationStages.HrScreening] = "HR screening",
            [ApplicationStages.TechnicalInterview] = "Technical interview",
            [ApplicationStages.ManagerInterview] = "Manager interview",
            [ApplicationStages.OfferExtended] = "Offer extended",
            [ApplicationStages.Hired] = "Hired",
            [ApplicationStages.Rejected] = "Rejected",
        },
    };

    private static readonly Dictionary<string, string> Received = new(StringComparer.Ordinal)
    {
        ["it"] = "Grazie, la tua candidatura è stata ricevuta.",
        ["de"] = "Vielen Dank, Ihre Bewerbung ist eingegangen.",
        ["fr"] = "Merci, votre candidature a bien été reçue.",
        ["en"] = "Thank you, your application has been received.",
    };

    private static readonly Dictionary<string, (string Requirements, string Benefits)> Sections = new(StringComparer.Ordinal)
    {
        ["it"] = ("Requisiti", "Cosa offriamo"),
        ["de"] = ("Anforderungen", "Was wir bieten"),
        ["fr"] = ("Profil recherché", "Ce que nous offrons"),
        ["en"] = ("Requirements", "What we offer"),
    };

    private static readonly string[] AutoEmailStages =
    [
        ApplicationStages.Applied,
        ApplicationStages.TechnicalInterview,
        ApplicationStages.ManagerInterview,
        ApplicationStages.Rejected,
    ];

    /// <summary>Gets the label of a stage in a locale.</summary>
    /// <param name="stage">The stage.</param>
    /// <param name="locale">The locale.</param>
    /// <returns>The label.</returns>
    public static string StageLabel(string stage, string locale)
    {
        ArgumentNullException.ThrowIfNull(stage);
        ArgumentNullException.ThrowIfNull(locale);
        return StageLabels[RecruitingLocales.LanguageOf(locale)][stage];
    }

    /// <summary>Tells whether a stage sends an e-mail on its own until the company chooses.</summary>
    /// <param name="stage">The stage.</param>
    /// <returns><see langword="true"/> when the stage sends an e-mail by default.</returns>
    public static bool AutoEmail(string stage) => AutoEmailStages.Contains(stage, StringComparer.Ordinal);

    /// <summary>Gets the confirmation shown to a candidate whose application was received.</summary>
    /// <param name="locale">The locale.</param>
    /// <returns>The message.</returns>
    public static string ApplicationReceived(string locale)
    {
        ArgumentNullException.ThrowIfNull(locale);
        return Received[RecruitingLocales.LanguageOf(locale)];
    }

    /// <summary>Gets the heading of a section of a job description.</summary>
    /// <param name="section">The section: requirements or benefits.</param>
    /// <param name="locale">The locale.</param>
    /// <returns>The heading.</returns>
    public static string SectionLabel(string section, string locale)
    {
        ArgumentNullException.ThrowIfNull(section);
        ArgumentNullException.ThrowIfNull(locale);
        var (requirements, benefits) = Sections[RecruitingLocales.LanguageOf(locale)];
        return string.Equals(section, "requirements", StringComparison.Ordinal) ? requirements : benefits;
    }

    /// <summary>Picks the closest publication locale for the language of the request: an exact match, else by language, else English.</summary>
    /// <param name="locale">The locale of the request, such as it, de-CH or fr.</param>
    /// <returns>A locale of <see cref="RecruitingLocales"/>.</returns>
    public static string LocaleOf(string? locale)
    {
        var name = locale?.Trim() ?? string.Empty;
        var exact = RecruitingLocales.All.FirstOrDefault(x => string.Equals(x, name, StringComparison.OrdinalIgnoreCase));
        if (exact is not null)
        {
            return exact;
        }

        var language = name.Length >= 2 ? name[..2].ToLowerInvariant() : string.Empty;
        return language switch
        {
            "it" => RecruitingLocales.ItalianSwitzerland,
            "de" => RecruitingLocales.GermanSwitzerland,
            "fr" => RecruitingLocales.FrenchSwitzerland,
            _ => RecruitingLocales.English,
        };
    }
}
