// <copyright file="ItalianStatutoryStrategy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.StatutoryFinancials;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The rules of the Italian civil code and OIC standards.</summary>
public sealed class ItalianStatutoryStrategy : IStatutoryStrategy
{
    private static readonly StatutoryThresholds Micro = new(220_000m, 440_000m, 5);
    private static readonly StatutoryThresholds Abbreviated = new(5_500_000m, 11_000_000m, 50);

    /// <inheritdoc/>
    public string Jurisdiction => "IT";

    /// <inheritdoc/>
    public string AllocationArticle => "Art. 2430 c.c.";

    /// <inheritdoc/>
    public string PdfAProfile => "PDF/A-1b";

    /// <inheritdoc/>
    public string CashFlowLabel => "OIC 10";

    /// <inheritdoc/>
    public string TaxonomyVersion => "PCI_2018-11-04";

    /// <inheritdoc/>
#pragma warning disable S5332 // XBRL taxonomy namespaces and schemes are identifiers, not network endpoints.
    public XbrlTaxonomy Taxonomy => new(
        "itcc-ci",
        "http://www.xbrl.org/it/fr/gaap/ci/cor/2018-11-04",
        "http://www.infocamere.it/itnn/fr/itcc/ci/ep/2018-11-04/itcc-ci-ese-2018-11-04.xsd",
        TaxonomyVersion,
        "EUR",
        "http://www.registroimprese.it");
#pragma warning restore S5332

    /// <inheritdoc/>
    public IReadOnlyList<string> IncomeStatementMethods(string standard) => [StatutoryVocabulary.TotalCost];

    /// <inheritdoc/>
    public bool CashFlowRequired(string standard, EntityMetricsDto metrics) =>
        string.Equals(standard, StatutoryVocabulary.ItOrdinary, StringComparison.Ordinal);

    /// <inheritdoc/>
    public EligibilityDto EvaluateEligibility(EntityMetricsDto metrics, string standard)
    {
        var micro = Micro.ExceededBy(metrics);
        var abbreviated = Abbreviated.ExceededBy(metrics);
        var (recommended, message) = Recommend(micro.Count, abbreviated.Count);
        var isMicro = string.Equals(standard, StatutoryVocabulary.ItMicro, StringComparison.Ordinal);
        var isAbbreviated = string.Equals(standard, StatutoryVocabulary.ItAbbreviated, StringComparison.Ordinal);
        return new EligibilityDto
        {
            RecommendedStandard = recommended,
            ChosenAllowed = (!isMicro || micro.Count <= 1) && (!isAbbreviated || abbreviated.Count <= 1),
            Exceeded = isMicro ? micro : abbreviated,
            Limits = (isMicro ? Micro : Abbreviated).ToLimits(),
            MessageKey = message,
            Warnings = Override(standard, recommended),
            RequiredStatements = RequiredStatements(standard),
            Metrics = metrics,
        };
    }

    /// <inheritdoc/>
    public RoundingCodes RoundingCodes(string method) =>
        new("it.bs.pn.ix", "it.bs.pn.round", "it.bs.assets", "it.bs.liabilities", "it.is.profit", "it.is.a.round", "it.is.b.round");

    /// <inheritdoc/>
    public NoteStructureDto NoteStructure(string standard) => standard switch
    {
        StatutoryVocabulary.ItMicro => new([], []),
        StatutoryVocabulary.ItAbbreviated => new(
            Keys("criteri_valutazione", "crediti_debiti", "patrimonio_netto", "compensi", "dipendenti", "impegni", "imposte", "fatti_successivi", "destinazione_risultato"),
            ["fixed_assets", "equity", "maturity", "compensation", "workforce"]),
        _ => new(
            Keys("criteri_valutazione", "immobilizzazioni", "crediti_debiti", "patrimonio_netto", "compensi", "dipendenti", "leasing", "impegni", "parti_correlate", "imposte", "fatti_successivi", "continuita", "destinazione_risultato"),
            ["fixed_assets", "equity", "maturity", "compensation", "leases", "off_balance", "workforce", "related_parties", "taxes"]),
    };

    private static (string Standard, string Message) Recommend(int microExceeded, int abbreviatedExceeded)
    {
        if (microExceeded <= 1)
        {
            return (StatutoryVocabulary.ItMicro, "eligibility.micro");
        }

        return abbreviatedExceeded <= 1
            ? (StatutoryVocabulary.ItAbbreviated, "eligibility.abbreviated")
            : (StatutoryVocabulary.ItOrdinary, "eligibility.ordinary");
    }

    private static List<EligibilityWarningDto> Override(string standard, string recommended)
    {
        if (string.Equals(standard, recommended, StringComparison.Ordinal))
        {
            return [];
        }

        var parameters = new Dictionary<string, string>(StringComparer.Ordinal) { ["standard"] = standard, ["recommended"] = recommended };
        return [new EligibilityWarningDto { Code = "validation.eligibility_override", Params = parameters }];
    }

    private static List<string> Keys(params string[] names) => [.. names.Select(n => "it.notes." + n)];

    private static List<string> RequiredStatements(string standard) => standard switch
    {
        StatutoryVocabulary.ItMicro => ["balance_sheet", "income_statement"],
        StatutoryVocabulary.ItAbbreviated => ["balance_sheet", "income_statement", "notes"],
        _ => ["balance_sheet", "income_statement", "cash_flow", "notes", "management_report"],
    };
}
