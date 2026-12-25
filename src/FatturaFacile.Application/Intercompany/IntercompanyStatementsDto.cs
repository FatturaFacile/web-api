// <copyright file="IntercompanyStatementsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The consolidated statements of a run in a reporting standard.
/// </summary>
public sealed record IntercompanyStatementsDto
{
    /// <summary>Gets the run.</summary>
    public Guid RunId { get; init; }

    /// <summary>Gets the standard.</summary>
    public string Standard { get; init; } = string.Empty;

    /// <summary>Gets the group currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the start of the period.</summary>
    public DateOnly PeriodStart { get; init; }

    /// <summary>Gets the end of the period.</summary>
    public DateOnly PeriodEnd { get; init; }

    /// <summary>Gets the translation reserve.</summary>
    public string TranslationReserve { get; init; } = string.Empty;

    /// <summary>Gets the non-controlling interests.</summary>
    public IntercompanyNciTotalsDto Nci { get; init; } = new();

    /// <summary>Gets the presentation.</summary>
    public IntercompanyPresentationDto Presentation { get; init; } = new();

    /// <summary>Gets the balance sheet, when asked.</summary>
    public IntercompanyStatementDto? BalanceSheet { get; init; }

    /// <summary>Gets the income statement, when asked.</summary>
    public IntercompanyStatementDto? IncomeStatement { get; init; }

    /// <summary>Gets the cash flow statement, when asked.</summary>
    public IntercompanyCashFlowDto? CashFlow { get; init; }
}
