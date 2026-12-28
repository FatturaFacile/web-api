// <copyright file="IntercompanyStandardProfiles.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The presentation of the consolidated statements in Swiss GAAP FER 30, IFRS 10 and OIC 17. The figures are the same: the profile
/// decides the order of the sections, the layout of the income statement, the labels and the disclosures.
/// </summary>
public static class IntercompanyStandardProfiles
{
    /// <summary>The nature layout of the income statement (art. 2425 c.c.).</summary>
    public const string Nature = "nature";

    private const string Function = "function";

    /// <summary>The profile of a standard.</summary>
    /// <param name="standard">The standard code.</param>
    /// <returns>The profile; FER 30 for an unknown code.</returns>
    public static IntercompanyPresentationDto For(string standard) => standard switch
    {
        "ifrs10" => Build("ifrs10", "IFRS 10", ["assets", "equity", "liabilities"], Function, extraordinary: false, "capitalise_impairment_only", "IAS 7"),
        "oic17" => Build("oic17", "OIC 17", ["assets", "equity", "liabilities"], Nature, extraordinary: false, "capitalise_amortise", "OIC 10"),
        _ => Build("fer30", "Swiss GAAP FER 30", ["assets", "liabilities", "equity"], Function, extraordinary: true, "offset_or_capitalise", "FER 4"),
    };

    private static IntercompanyPresentationDto Build(string code, string framework, IReadOnlyList<string> order, string layout, bool extraordinary, string goodwill, string cashFlow) => new()
    {
        Standard = code,
        Framework = framework,
        NameKey = "intercompany.standard." + code,
        BalanceSheetOrder = order,
        IncomeLayout = layout,
        IncomeSections = string.Equals(layout, Nature, StringComparison.Ordinal) ? ["value_of_production", "cost_of_production"] : ["revenue", "cogs", "operating_expenses"],
        NciInEquity = true,
        ExtraordinaryItems = extraordinary,
        GoodwillTreatment = goodwill,
        CashFlowMethod = "indirect",
        CashFlowReference = cashFlow,
        TranslationReserveLabelKey = "intercompany.statements." + code + ".translation_reserve",
        NciLabelKey = "intercompany.statements." + code + ".nci",
    };
}
