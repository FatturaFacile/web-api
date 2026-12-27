// <copyright file="TerminologyPresets.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>The built-in vertical terminology presets: funeral services, law firms, real estate and construction.</summary>
public static class TerminologyPresets
{
    /// <summary>Gets the presets, ordered by code.</summary>
    public static IReadOnlyList<TerminologyPreset> All { get; } =
    [
        Create(
            "CONSTRUCTION_110",
            autoApply: false,
            customer: ["Committente", "Principal", "Bauherr", "Maître d’ouvrage"],
            projects: ["Cantieri", "Sites", "Baustellen", "Chantiers"],
            project: ["Cantiere", "Site", "Baustelle", "Chantier"],
            quotes: ["Offerte di lavori", "Works tenders", "Werkofferten", "Offres de travaux"],
            workOrders: ["Ordini di lavoro di cantiere", "Site work orders", "Baustellenaufträge", "Ordres de travail de chantier"]),
        Create(
            "FUNERAL_140",
            autoApply: true,
            customer: ["Famiglia", "Family", "Angehörige", "Famille"],
            projects: ["Servizi funebri", "Funeral services", "Bestattungen", "Obsèques"],
            project: ["Servizio funebre", "Funeral service", "Bestattung", "Obsèques"],
            quotes: ["Preventivi funebri", "Funeral estimates", "Bestattungsofferten", "Devis funéraires"],
            workOrders: ["Cerimonie e servizi", "Ceremonies and services", "Trauerfeiern und Dienste", "Cérémonies et services"]),
        Create(
            "LEGAL_157",
            autoApply: false,
            customer: ["Mandante", "Client", "Mandant", "Mandant"],
            projects: ["Pratiche", "Matters", "Fälle", "Dossiers"],
            project: ["Pratica", "Matter", "Fall", "Dossier"],
            quotes: ["Preventivi di onorario", "Fee estimates", "Honorarofferten", "Devis d’honoraires"],
            workOrders: ["Incarichi", "Assignments", "Aufträge", "Missions"]),
        Create(
            "REAL_ESTATE_132",
            autoApply: false,
            customer: ["Cliente", "Client", "Auftraggeber", "Client"],
            projects: ["Immobili", "Properties", "Objekte", "Biens"],
            project: ["Immobile", "Property", "Objekt", "Bien"],
            quotes: ["Proposte d’acquisto", "Purchase offers", "Kaufangebote", "Offres d’achat"],
            workOrders: ["Interventi sugli immobili", "Property works", "Arbeiten an Objekten", "Interventions sur les biens"]),
    ];

    /// <summary>Finds a preset by code.</summary>
    /// <param name="code">The code.</param>
    /// <returns>The preset, or <see langword="null"/>.</returns>
    public static TerminologyPreset? Find(string? code) =>
        All.FirstOrDefault(p => string.Equals(p.VerticalCode, code?.Trim(), StringComparison.OrdinalIgnoreCase));

    /// <summary>Builds a preset; each text is given as Italian, English, German, French.</summary>
    /// <param name="code">The code.</param>
    /// <param name="autoApply">Whether activating the module applies it.</param>
    /// <param name="customer">The customer.</param>
    /// <param name="projects">The projects.</param>
    /// <param name="project">The project.</param>
    /// <param name="quotes">The quotes.</param>
    /// <param name="workOrders">The work orders.</param>
    /// <returns>The preset.</returns>
    private static TerminologyPreset Create(string code, bool autoApply, string[] customer, string[] projects, string[] project, string[] quotes, string[] workOrders)
    {
        (string Key, string[] Texts)[] entries =
        [
            ("SALES.COL_CLIENT", customer),
            ("RES.F.customer_name", customer),
            ("PAGE_TITLE.PROGETTI", projects),
            ("PRJ.LBL_PROJECT", project),
            ("RES.F.project_id", project),
            ("PAGE_TITLE.PREVENTIVI", quotes),
            ("BREADCRUMB.PREVENTIVI", quotes),
            ("FS_WORK_ORDERS.TITLE", workOrders),
            ("NAV.FS_WORK_ORDERS", workOrders),
        ];
        (string Locale, int Column)[] locales = [("it-CH", 0), ("it-IT", 0), ("en", 1), ("de-CH", 2), ("fr-CH", 3)];
        var dictionaries = locales.ToDictionary(
            l => l.Locale,
            l => (IReadOnlyDictionary<string, string>)entries.ToDictionary(e => e.Key, e => e.Texts[l.Column], StringComparer.Ordinal),
            StringComparer.Ordinal);
        var flat = dictionaries
            .SelectMany(d => d.Value.Select(e => (Key: d.Key + "|" + e.Key, e.Value)))
            .ToDictionary(e => e.Key, e => e.Value, StringComparer.Ordinal);
        return new TerminologyPreset(code, autoApply, dictionaries, BundleVersions.Hash(flat));
    }
}
