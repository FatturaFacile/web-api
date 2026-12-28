// <copyright file="DocumentContent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Everything the deposit documents of a dossier are written from.</summary>
public sealed record DocumentContent
{
    /// <summary>Gets the texts of the dossier.</summary>
    public required StatutoryTexts Texts { get; init; }

    /// <summary>Gets the placeholder values of the wordings.</summary>
    public required IReadOnlyDictionary<string, string> Placeholders { get; init; }

    /// <summary>Gets the decimals of the amounts.</summary>
    public required int Scale { get; init; }

    /// <summary>Gets the balance sheet.</summary>
    public required IReadOnlyList<StatutoryLineDto> BalanceSheet { get; init; }

    /// <summary>Gets the income statement.</summary>
    public required IReadOnlyList<StatutoryLineDto> IncomeStatement { get; init; }

    /// <summary>Gets the cash flow statement.</summary>
    public IReadOnlyList<StatutoryLineDto> CashFlow { get; init; } = [];

    /// <summary>Gets a value indicating whether the dossier belongs to the Italian rules.</summary>
    public bool Italian { get; init; }

    /// <summary>Gets the name of the cash flow rule.</summary>
    public string CashFlowLabel { get; init; } = string.Empty;

    /// <summary>Gets the notes.</summary>
    public NotesDto? Notes { get; init; }

    /// <summary>Gets the proposed allocation.</summary>
    public ProfitAllocationDto? Allocation { get; init; }

    /// <summary>Gets the indicators.</summary>
    public required IndicatorsDto Indicators { get; init; }

    /// <summary>Gets the validation of the XBRL instance.</summary>
    public ValidationReportDto? Validation { get; init; }
}
