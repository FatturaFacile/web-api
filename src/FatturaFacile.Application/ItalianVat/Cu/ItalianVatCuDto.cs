// <copyright file="ItalianVatCuDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.ItalianVat;

namespace FatturaFacile.Application.ItalianVat.Cu;

/// <summary>
/// A certification as returned by the API.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Year">The year.</param>
/// <param name="SupplierId">The recipient contact.</param>
/// <param name="RecipientName">The recipient name.</param>
/// <param name="RecipientTaxCode">The recipient tax code.</param>
/// <param name="RecipientVatNumber">The recipient VAT number.</param>
/// <param name="RecipientKind">The recipient kind.</param>
/// <param name="ReasonCode">The reason code.</param>
/// <param name="GrossAmount">The amount paid.</param>
/// <param name="NonTaxableAmount">The part not subject to withholding.</param>
/// <param name="TaxableAmount">The taxable amount.</param>
/// <param name="WithheldAmount">The tax withheld.</param>
/// <param name="ContributionsAmount">The contributions withheld.</param>
/// <param name="PaymentsCount">The number of payments.</param>
/// <param name="Status">The status.</param>
/// <param name="ValidationErrors">The validation issues.</param>
/// <param name="IssuedAt">When it was issued.</param>
public sealed record ItalianVatCuDto(
    Guid Id,
    int Year,
    Guid SupplierId,
    string RecipientName,
    string? RecipientTaxCode,
    string? RecipientVatNumber,
    string RecipientKind,
    string ReasonCode,
    [property: FixedScaleDecimal(2)] decimal GrossAmount,
    [property: FixedScaleDecimal(2)] decimal NonTaxableAmount,
    [property: FixedScaleDecimal(2)] decimal TaxableAmount,
    [property: FixedScaleDecimal(2)] decimal WithheldAmount,
    [property: FixedScaleDecimal(2)] decimal ContributionsAmount,
    int PaymentsCount,
    string Status,
    IReadOnlyList<ItalianVatCuIssue>? ValidationErrors,
    DateTime? IssuedAt)
{
    /// <summary>Maps a certification.</summary>
    /// <param name="certification">The certification.</param>
    /// <returns>The DTO.</returns>
    public static ItalianVatCuDto From(ItalianVatCuCertification certification)
    {
        ArgumentNullException.ThrowIfNull(certification);
        return new ItalianVatCuDto(
            certification.Id,
            certification.Year,
            certification.SupplierId,
            certification.RecipientName,
            certification.RecipientTaxCode,
            certification.RecipientVatNumber,
            certification.RecipientKind,
            certification.ReasonCode,
            certification.GrossAmount,
            certification.NonTaxableAmount,
            certification.TaxableAmount,
            certification.WithheldAmount,
            certification.ContributionsAmount,
            certification.PaymentsCount,
            certification.Status,
            certification.ValidationErrorsJson is { } json ? ItalianVatJson.Read<List<ItalianVatCuIssue>>(json) : null,
            certification.IssuedAt);
    }
}
