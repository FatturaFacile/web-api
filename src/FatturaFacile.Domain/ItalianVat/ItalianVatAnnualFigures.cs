// <copyright file="ItalianVatAnnualFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ItalianVat;

/// <summary>
/// The result of the calculation of an annual VAT reconciliation.
/// </summary>
public sealed record ItalianVatAnnualFigures
{
    /// <summary>Gets the periodic settlements, as a JSON array.</summary>
    public string PeriodsJson { get; init; } = "[]";

    /// <summary>Gets the VAT due of the year.</summary>
    public decimal TotalOutputVat { get; init; }

    /// <summary>Gets the VAT deducted in the year.</summary>
    public decimal TotalInputVat { get; init; }

    /// <summary>Gets the pro-rata percentage.</summary>
    public int ProRataPercentage { get; init; } = 100;

    /// <summary>Gets the pro-rata adjustment (positive: more VAT to deduct).</summary>
    public decimal ProRataAdjustment { get; init; }

    /// <summary>Gets the credit of the previous year.</summary>
    public decimal PriorYearCredit { get; init; }

    /// <summary>Gets the quarterly interest of the year.</summary>
    public decimal InterestTotal { get; init; }

    /// <summary>Gets the payments made, interest included.</summary>
    public decimal PaidTotal { get; init; }

    /// <summary>Gets the VAT still due for the year.</summary>
    public decimal AnnualDebit { get; init; }

    /// <summary>Gets the VAT credit of the year.</summary>
    public decimal AnnualCredit { get; init; }

    /// <summary>Gets the balance of the Erario c/IVA account.</summary>
    public decimal LedgerBalance { get; init; }

    /// <summary>Gets the difference between the settlements and the ledger.</summary>
    public decimal Difference { get; init; }

    /// <summary>Gets a value indicating whether the year reconciles.</summary>
    public bool IsReconciled { get; init; }

    /// <summary>Gets the diagnostics, as a JSON array.</summary>
    public string DiagnosticsJson { get; init; } = "[]";
}
