// <copyright file="IntercompanyPresentationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// What differs in the presentation of the statements between the reporting standards.
/// </summary>
public sealed record IntercompanyPresentationDto
{
    /// <summary>Gets the standard.</summary>
    public string Standard { get; init; } = string.Empty;

    /// <summary>Gets the framework.</summary>
    public string Framework { get; init; } = string.Empty;

    /// <summary>Gets the translation key of the name.</summary>
    public string NameKey { get; init; } = string.Empty;

    /// <summary>Gets the order of the balance sheet sections.</summary>
    public IReadOnlyList<string> BalanceSheetOrder { get; init; } = [];

    /// <summary>Gets the layout of the income statement: function or nature.</summary>
    public string IncomeLayout { get; init; } = string.Empty;

    /// <summary>Gets the sections of the income statement.</summary>
    public IReadOnlyList<string> IncomeSections { get; init; } = [];

    /// <summary>Gets a value indicating whether the non-controlling interests are part of equity.</summary>
    public bool NciInEquity { get; init; }

    /// <summary>Gets a value indicating whether extraordinary items are shown.</summary>
    public bool ExtraordinaryItems { get; init; }

    /// <summary>Gets the goodwill treatment.</summary>
    public string GoodwillTreatment { get; init; } = string.Empty;

    /// <summary>Gets the cash flow method.</summary>
    public string CashFlowMethod { get; init; } = string.Empty;

    /// <summary>Gets the cash flow standard.</summary>
    public string CashFlowReference { get; init; } = string.Empty;

    /// <summary>Gets the translation key of the translation reserve.</summary>
    public string TranslationReserveLabelKey { get; init; } = string.Empty;

    /// <summary>Gets the translation key of the non-controlling interests.</summary>
    public string NciLabelKey { get; init; } = string.Empty;
}
