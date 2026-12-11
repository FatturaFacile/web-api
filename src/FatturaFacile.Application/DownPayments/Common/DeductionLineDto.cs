// <copyright file="DeductionLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.DownPayments;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// A deduction line of the final settlement invoice of a chain.
/// </summary>
/// <param name="Id">The line.</param>
/// <param name="FinalInvoiceId">The final invoice.</param>
/// <param name="ReferencedLinkId">The link of the advance invoice.</param>
/// <param name="ReferencedInvoiceNumber">The number of the advance invoice.</param>
/// <param name="ReferencedInvoiceDate">The date of the advance invoice.</param>
/// <param name="VatPercentage">The VAT rate.</param>
/// <param name="DeductedNet">The net deducted.</param>
/// <param name="DeductedVat">The VAT deducted.</param>
/// <param name="DeductedGross">The gross deducted.</param>
public sealed record DeductionLineDto(
    Guid Id,
    Guid FinalInvoiceId,
    Guid? ReferencedLinkId,
    string? ReferencedInvoiceNumber,
    DateOnly? ReferencedInvoiceDate,
    [property: FixedScaleDecimal(3)] decimal VatPercentage,
    [property: FixedScaleDecimal(2)] decimal DeductedNet,
    [property: FixedScaleDecimal(2)] decimal DeductedVat,
    [property: FixedScaleDecimal(2)] decimal DeductedGross)
{
    /// <summary>Presents a deduction line.</summary>
    /// <param name="line">The line.</param>
    /// <returns>The line as shown.</returns>
    public static DeductionLineDto From(FinalSettlementDeductionLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return new DeductionLineDto(
            line.Id,
            line.FinalInvoiceId,
            line.ReferencedLinkId,
            line.ReferencedInvoiceNumber,
            line.ReferencedInvoiceDate,
            line.VatPercentage,
            line.DeductedNet,
            line.DeductedVat,
            line.DeductedGross);
    }
}
