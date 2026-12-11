// <copyright file="LinkVatLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.DownPayments;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// The per-VAT-rate analytical line of a link.
/// </summary>
/// <param name="Id">The line.</param>
/// <param name="VatRateId">The VAT rate of the catalog.</param>
/// <param name="VatCode">The VAT code.</param>
/// <param name="VatPercentage">The VAT rate.</param>
/// <param name="NetAmount">The net stated.</param>
/// <param name="VatAmount">The VAT stated.</param>
/// <param name="GrossAmount">The gross stated.</param>
/// <param name="SettledNetAmount">The net deducted by the final invoice.</param>
/// <param name="SettledVatAmount">The VAT deducted.</param>
/// <param name="SettledGrossAmount">The gross deducted.</param>
/// <param name="ResidualNetAmount">The net still open.</param>
/// <param name="ResidualVatAmount">The VAT still open.</param>
/// <param name="ResidualGrossAmount">The gross still open.</param>
/// <param name="CreditedNetAmount">The net credited.</param>
/// <param name="CreditedVatAmount">The VAT credited.</param>
/// <param name="CreditedGrossAmount">The gross credited.</param>
public sealed record LinkVatLineDto(
    Guid Id,
    Guid? VatRateId,
    string VatCode,
    [property: FixedScaleDecimal(3)] decimal VatPercentage,
    [property: FixedScaleDecimal(2)] decimal NetAmount,
    [property: FixedScaleDecimal(2)] decimal VatAmount,
    [property: FixedScaleDecimal(2)] decimal GrossAmount,
    [property: FixedScaleDecimal(2)] decimal SettledNetAmount,
    [property: FixedScaleDecimal(2)] decimal SettledVatAmount,
    [property: FixedScaleDecimal(2)] decimal SettledGrossAmount,
    [property: FixedScaleDecimal(2)] decimal ResidualNetAmount,
    [property: FixedScaleDecimal(2)] decimal ResidualVatAmount,
    [property: FixedScaleDecimal(2)] decimal ResidualGrossAmount,
    [property: FixedScaleDecimal(2)] decimal CreditedNetAmount,
    [property: FixedScaleDecimal(2)] decimal CreditedVatAmount,
    [property: FixedScaleDecimal(2)] decimal CreditedGrossAmount)
{
    /// <summary>Presents a line.</summary>
    /// <param name="line">The line.</param>
    /// <returns>The line as shown.</returns>
    public static LinkVatLineDto From(DownPaymentLinkVatLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return new LinkVatLineDto(
            line.Id,
            line.VatRateId,
            line.VatCode,
            line.VatPercentage,
            line.NetAmount,
            line.VatAmount,
            line.GrossAmount,
            line.SettledNetAmount,
            line.SettledVatAmount,
            line.SettledGrossAmount,
            line.ResidualNetAmount,
            line.ResidualVatAmount,
            line.ResidualGrossAmount,
            line.CreditedNetAmount,
            line.CreditedVatAmount,
            line.CreditedGrossAmount);
    }
}
