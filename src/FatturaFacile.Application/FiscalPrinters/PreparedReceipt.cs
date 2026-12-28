// <copyright file="PreparedReceipt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>A receipt that passed the country rules.</summary>
/// <param name="Draft">The request.</param>
/// <param name="CountryCode">The country.</param>
/// <param name="TotalAmount">The total.</param>
/// <param name="CashAmount">The cash to take.</param>
/// <param name="ElectronicAmount">The electronic payment.</param>
/// <param name="VatBreakdown">The VAT totals.</param>
public sealed record PreparedReceipt(ReceiptDraft Draft, string CountryCode, decimal TotalAmount, decimal CashAmount, decimal ElectronicAmount, IReadOnlyList<VatBreakdownRow> VatBreakdown)
{
    /// <summary>Gets the RT department of each line, in line order.</summary>
    public IReadOnlyList<int> LineDepartments { get; init; } = [];

    /// <summary>Gets the cash rounding, rounded minus exact.</summary>
    public decimal CashRoundingDelta { get; init; }

    /// <summary>Gets the lottery code.</summary>
    public string? LotteryCode { get; init; }

    /// <summary>Gets the customer tax code.</summary>
    public string? CustomerTaxId { get; init; }

    /// <summary>Gets the printed reference to the reversed document.</summary>
    public string? OriginalReferenceText { get; init; }

    /// <summary>Gets the Swiss UID-MWST.</summary>
    public string? UidMwst { get; init; }

    /// <summary>Gets the department of a line.</summary>
    /// <param name="index">The line index.</param>
    /// <returns>The department.</returns>
    public int DepartmentOf(int index) => index < LineDepartments.Count ? LineDepartments[index] : 1;
}
