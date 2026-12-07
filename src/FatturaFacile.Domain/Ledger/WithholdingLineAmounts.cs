// <copyright file="WithholdingLineAmounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The amounts and codes of a line of a withholding settlement.
/// </summary>
/// <param name="Reason">The reason code of the withholding.</param>
/// <param name="F24Code">The F24 tax code, if the tax is paid with the F24 form.</param>
/// <param name="GrossPaid">The gross amount the payment stands for.</param>
/// <param name="TaxableAmount">The taxable amount.</param>
/// <param name="RatePercent">The withholding rate in percent.</param>
/// <param name="WithheldAmount">The tax withheld.</param>
/// <param name="DetailAssumed">Whether the taxable amount was assumed.</param>
public sealed record WithholdingLineAmounts(
    string? Reason,
    string? F24Code,
    decimal GrossPaid,
    decimal TaxableAmount,
    decimal? RatePercent,
    decimal WithheldAmount,
    bool DetailAssumed);
