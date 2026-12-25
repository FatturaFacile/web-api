// <copyright file="SwissStatutoryStrategy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.StatutoryFinancials;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The rules of the Swiss Code of Obligations and Swiss GAAP FER.</summary>
public sealed class SwissStatutoryStrategy : IStatutoryStrategy
{
    private static readonly StatutoryThresholds Large = new(20_000_000m, 40_000_000m, 250);

    /// <inheritdoc/>
    public string Jurisdiction => "CH";

    /// <inheritdoc/>
    public string AllocationArticle => "Art. 671 CO";

    /// <inheritdoc/>
    public string PdfAProfile => "PDF/A-2b";

    /// <inheritdoc/>
    public string CashFlowLabel => "FER 4";

    /// <inheritdoc/>
    public string TaxonomyVersion => "CH_CO_959_2024";

    /// <inheritdoc/>
    public XbrlTaxonomy Taxonomy => new(
        "ch-co",
        "urn:fatturafacile:xbrl:ch-co:2024",
        "urn:fatturafacile:xbrl:ch-co:2024:entry-point.xsd",
        TaxonomyVersion,
        "CHF",
        "https://www.uid.admin.ch");

    /// <inheritdoc/>
    public IReadOnlyList<string> IncomeStatementMethods(string standard) => [StatutoryVocabulary.TotalCost, StatutoryVocabulary.CostOfSales];

    /// <inheritdoc/>
    public bool CashFlowRequired(string standard, EntityMetricsDto metrics) =>
        string.Equals(standard, StatutoryVocabulary.ChFer, StringComparison.Ordinal) || Large.ExceededBy(metrics).Count >= 2;

    /// <inheritdoc/>
    public EligibilityDto EvaluateEligibility(EntityMetricsDto metrics, string standard) => new()
    {
        RecommendedStandard = standard,
        ChosenAllowed = true,
        Exceeded = Large.ExceededBy(metrics),
        Limits = Large.ToLimits(),
        MessageKey = "eligibility.ch_co",
        RequiredStatements = CashFlowRequired(standard, metrics)
            ? ["balance_sheet", "income_statement", "cash_flow", "notes", "management_report"]
            : ["balance_sheet", "income_statement", "notes"],
        Metrics = metrics,
    };

    /// <inheritdoc/>
    public RoundingCodes RoundingCodes(string method)
    {
        var prefix = string.Equals(method, StatutoryVocabulary.CostOfSales, StringComparison.Ordinal) ? "ch.is.cs." : "ch.is.tc.";
        return new("ch.bs.profit", "ch.bs.round_res", "ch.bs.assets", "ch.bs.liabilities", prefix + "profit", prefix + "round_inc", prefix + "round_cost");
    }

    /// <inheritdoc/>
    public NoteStructureDto NoteStructure(string standard)
    {
        List<string> sections = ["principles", "fixed_assets", "liabilities", "participations", "fte", "leasing", "guarantees", "treasury_shares", "hidden_reserves", "related_parties", "subsequent_events", "profit_allocation"];
        if (string.Equals(standard, StatutoryVocabulary.ChFer, StringComparison.Ordinal))
        {
            sections.Insert(1, "fer_framework");
        }

        return new([.. sections.Select(s => "ch.notes." + s)], ["fixed_assets", "equity", "maturity", "leases", "off_balance", "workforce", "related_parties", "taxes"]);
    }
}
