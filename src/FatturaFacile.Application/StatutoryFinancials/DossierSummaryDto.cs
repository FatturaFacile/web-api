// <copyright file="DossierSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>A dossier in the list.</summary>
public record DossierSummaryDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the title.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the fiscal year identifier.</summary>
    public Guid FiscalYearId { get; init; }

    /// <summary>Gets the fiscal year.</summary>
    public FiscalYearRefDto? FiscalYear { get; init; }

    /// <summary>Gets the comparative fiscal year.</summary>
    public Guid? ComparativePriorYearId { get; init; }

    /// <summary>Gets the accounting standard.</summary>
    public string AccountingStandard { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the rounding mode.</summary>
    public string RoundingToUnitMode { get; init; } = string.Empty;

    /// <summary>Gets the income statement method.</summary>
    public string IncomeStatementMethod { get; init; } = string.Empty;

    /// <summary>Gets the cash flow method.</summary>
    public string CashFlowMethod { get; init; } = string.Empty;

    /// <summary>Gets the language.</summary>
    public string Locale { get; init; } = string.Empty;

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the statements were generated.</summary>
    public bool HasStatements { get; init; }

    /// <summary>Gets the outcome of the last validation.</summary>
    public string ValidationStatus { get; init; } = string.Empty;

    /// <summary>Gets the net result.</summary>
    public string? NetResult { get; init; }

    /// <summary>Gets when the statements were generated.</summary>
    public DateTime? GeneratedAt { get; init; }

    /// <summary>Gets when the package was validated.</summary>
    public DateTime? ValidatedAt { get; init; }

    /// <summary>Gets when the dossier was locked.</summary>
    public DateTime? LockedAt { get; init; }

    /// <summary>Gets when the dossier was filed.</summary>
    public DateTime? FiledAt { get; init; }

    /// <summary>Gets when the dossier was created.</summary>
    public DateTime? CreatedAt { get; init; }
}
