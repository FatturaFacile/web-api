// <copyright file="LinkDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.DownPayments;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// A link of the analytical ledger of a chain with its VAT lines.
/// </summary>
/// <param name="Id">The link.</param>
/// <param name="InstallmentId">The installment.</param>
/// <param name="LinkType">The kind of document.</param>
/// <param name="DocumentId">The document.</param>
/// <param name="DocumentNumber">The number of the document.</param>
/// <param name="DocumentDate">The date of the document.</param>
/// <param name="ParentLinkId">The link it derives from.</param>
/// <param name="Status">The status.</param>
/// <param name="NetAmount">The net.</param>
/// <param name="VatAmount">The VAT.</param>
/// <param name="GrossAmount">The gross.</param>
/// <param name="CreditedGrossAmount">The gross credited.</param>
/// <param name="SettledGrossAmount">The gross deducted by the final invoice.</param>
/// <param name="VatLines">The VAT lines.</param>
public sealed record LinkDto(
    Guid Id,
    Guid? InstallmentId,
    string LinkType,
    Guid? DocumentId,
    string? DocumentNumber,
    DateOnly? DocumentDate,
    Guid? ParentLinkId,
    string Status,
    [property: FixedScaleDecimal(2)] decimal NetAmount,
    [property: FixedScaleDecimal(2)] decimal VatAmount,
    [property: FixedScaleDecimal(2)] decimal GrossAmount,
    [property: FixedScaleDecimal(2)] decimal CreditedGrossAmount,
    [property: FixedScaleDecimal(2)] decimal SettledGrossAmount,
    IReadOnlyList<LinkVatLineDto> VatLines)
{
    /// <summary>Presents a link.</summary>
    /// <param name="link">The link.</param>
    /// <param name="lines">Its VAT lines.</param>
    /// <returns>The link as shown.</returns>
    public static LinkDto From(DownPaymentLink link, IEnumerable<DownPaymentLinkVatLine> lines)
    {
        ArgumentNullException.ThrowIfNull(link);
        ArgumentNullException.ThrowIfNull(lines);
        return new LinkDto(
            link.Id,
            link.InstallmentId,
            link.LinkType,
            link.DocumentId,
            link.DocumentNumber,
            link.DocumentDate,
            link.ParentLinkId,
            link.Status,
            link.NetAmount,
            link.VatAmount,
            link.GrossAmount,
            link.CreditedGrossAmount,
            link.SettledGrossAmount,
            [.. lines.OrderBy(l => l.VatPercentage).ThenBy(l => l.Id).Select(LinkVatLineDto.From)]);
    }
}
