// <copyright file="CrmSalesCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>The standard pipelines, stages and loss reasons, translated in the five locales.</summary>
public static class CrmSalesCatalog
{
    /// <summary>Gets the standard pipelines; the first one is the default.</summary>
    public static IReadOnlyList<CrmCatalogPipeline> Pipelines { get; } =
    [
        new("default", "Core business — Switzerland", "CH", 10, string.Empty, Labels("Attività principale — Svizzera", "Kerngeschäft — Schweiz", "Activité principale — Suisse", "Core business — Switzerland")),
        new("italy", "Italian market", "IT", 20, "it_", Labels("Mercato Italia", "Italienischer Markt", "Marché italien", "Italian market")),
    ];

    /// <summary>Gets the standard stages of a catalog pipeline.</summary>
    public static IReadOnlyList<CrmCatalogStage> Stages { get; } =
    [
        new("discovery", "Qualification", 10, 10m, CrmForecastCategories.Pipeline, IsWon: false, IsLost: false, 21, Labels("Qualificazione", "Qualifizierung", "Qualification", "Qualification")),
        new("qualification", "Solution Presentation", 20, 25m, CrmForecastCategories.Pipeline, IsWon: false, IsLost: false, 21, Labels("Presentazione Soluzione", "Lösungspräsentation", "Présentation de la solution", "Solution Presentation")),
        new("proposal", "Quote Issued", 30, 50m, CrmForecastCategories.BestCase, IsWon: false, IsLost: false, 30, Labels("Offerta Emessa", "Angebot erstellt", "Offre émise", "Quote Issued")),
        new("negotiation", "Negotiation", 40, 75m, CrmForecastCategories.Commit, IsWon: false, IsLost: false, 15, Labels("Negoziazione", "Verhandlung", "Négociation", "Negotiation")),
        new("closed_won", "Closed Won", 90, 100m, CrmForecastCategories.Closed, IsWon: true, IsLost: false, 0, Labels("Chiusa Vinta", "Abgeschlossen — gewonnen", "Clôturée gagnée", "Closed Won")),
        new("closed_lost", "Closed Lost", 100, 0m, CrmForecastCategories.Omitted, IsWon: false, IsLost: true, 0, Labels("Chiusa Persa", "Abgeschlossen — verloren", "Clôturée perdue", "Closed Lost")),
    ];

    /// <summary>Gets the standard loss reasons.</summary>
    public static IReadOnlyList<CrmCatalogLossReason> LossReasons { get; } =
    [
        new("price", "Price", 10, RequiresCompetitor: false, Labels("Prezzo", "Preis", "Prix", "Price")),
        new("specific_competitor", "Specific competitor", 20, RequiresCompetitor: true, Labels("Concorrente specifico", "Bestimmter Wettbewerber", "Concurrent spécifique", "Specific competitor")),
        new("missing_features", "Missing features", 30, RequiresCompetitor: false, Labels("Mancanza funzionalità", "Fehlende Funktionen", "Fonctionnalités manquantes", "Missing features")),
        new("project_frozen", "Project frozen", 40, RequiresCompetitor: false, Labels("Progetto congelato", "Projekt eingefroren", "Projet gelé", "Project frozen")),
        new("no_decision", "No decision", 50, RequiresCompetitor: false, Labels("Nessuna decisione", "Keine Entscheidung", "Aucune décision", "No decision")),
        new("other", "Other", 90, RequiresCompetitor: false, Labels("Altro", "Sonstiges", "Autre", "Other")),
    ];

    private static string Labels(string italian, string german, string french, string english) =>
        CrmText.Json(new Dictionary<string, string?>(StringComparer.Ordinal)
        {
            ["it-CH"] = italian,
            ["de-CH"] = german,
            ["fr-CH"] = french,
            ["en"] = english,
            ["it-IT"] = italian,
        })!;
}
