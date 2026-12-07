// <copyright file="SwissVatPurchaseLineData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// A purchase line a caller sends to the calculation of a return instead of the postings of the ledger.
/// </summary>
/// <param name="NetAmount">The net amount.</param>
/// <param name="InputVatAmount">The input VAT.</param>
/// <param name="AfcBox">The box of the form the input VAT is reported in ("400" or "405"); "400" when empty.</param>
/// <param name="IsDeductible">Whether the input VAT can be deducted; true when empty.</param>
public sealed record SwissVatPurchaseLineData(decimal? NetAmount, decimal? InputVatAmount, string? AfcBox, bool? IsDeductible)
{
    /// <summary>
    /// Converts the line for the calculation engine.
    /// </summary>
    /// <returns>The engine input.</returns>
    public SwissVatPurchaseLineInput ToInput() => new(
        NetAmount.GetValueOrDefault(),
        InputVatAmount.GetValueOrDefault(),
        AfcBox ?? "400",
        IsDeductible ?? true);
}
