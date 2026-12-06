// <copyright file="PriceCheckLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Procurement.PriceChecks;

/// <summary>
/// The comparison of one invoice line with the order.
/// </summary>
/// <param name="Code">The article code of the invoice line.</param>
/// <param name="Description">The description of the invoice line.</param>
/// <param name="Quantity">The invoiced quantity, with four decimals.</param>
/// <param name="InvoicedUnitPrice">The invoiced unit price, with four decimals.</param>
/// <param name="PurchaseOrderLineId">The order line that matches.</param>
/// <param name="OrderedUnitPrice">The ordered unit price, with four decimals.</param>
/// <param name="ListUnitPrice">The list price valid on the day, with four decimals.</param>
/// <param name="VarianceAmount">The invoiced price less the ordered one, with four decimals.</param>
/// <param name="VariancePercent">The variance as a percentage of the ordered price, with two decimals.</param>
/// <param name="Status">The outcome (see <see cref="PriceCheckStatuses"/>).</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response contract that mirrors the Laravel response field by field.")]
public sealed record PriceCheckLineDto(
    string? Code,
    string? Description,
    string? Quantity,
    string InvoicedUnitPrice,
    Guid? PurchaseOrderLineId,
    string? OrderedUnitPrice,
    string? ListUnitPrice,
    string? VarianceAmount,
    string? VariancePercent,
    string Status);
