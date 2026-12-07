// <copyright file="SwissVatSaleLineData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Enums;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// A sales line (or a non-taxable flow) a caller sends to the calculation of a return instead of the postings of the ledger.
/// </summary>
/// <param name="NetAmount">The net amount.</param>
/// <param name="TaxRate">The VAT rate in percent; 0 when empty.</param>
/// <param name="TaxAmount">The VAT amount; worked out from the rate when empty.</param>
/// <param name="ExemptionType">The exemption type ("none", "exempt_with_deduction", "exempt_without_deduction" or "out_of_scope"); "none" when empty.</param>
/// <param name="AfcBox">The box of the form the line is reported in.</param>
/// <param name="SssRate">The flat rate of the line (flat rate method).</param>
/// <param name="IsCreditNote">Whether the line is a credit note.</param>
public sealed record SwissVatSaleLineData(
    decimal? NetAmount,
    decimal? TaxRate,
    decimal? TaxAmount,
    string? ExemptionType,
    string? AfcBox,
    decimal? SssRate,
    bool IsCreditNote)
{
    /// <summary>
    /// Gets the exemption types, in the order of <see cref="SwissVatExemptionType"/>.
    /// </summary>
    public static IReadOnlyList<string> ExemptionTypes { get; } = ["none", "exempt_with_deduction", "exempt_without_deduction", "out_of_scope"];

    /// <summary>
    /// Converts the line for the calculation engine.
    /// </summary>
    /// <returns>The engine input.</returns>
    public SwissVatSaleLineInput ToInput() => new(
        NetAmount.GetValueOrDefault(),
        TaxRate.GetValueOrDefault(),
        TaxAmount,
        ExemptionType is null ? SwissVatExemptionType.None : (SwissVatExemptionType)Math.Max(0, ExemptionTypes.ToList().IndexOf(ExemptionType)),
        AfcBox,
        SssRate,
        IsCreditNote);
}
