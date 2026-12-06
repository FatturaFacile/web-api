// <copyright file="RfqBidLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// A bid line as the API shows it (Laravel "SupplierBidLineResource").
/// </summary>
/// <param name="Id">The line identifier.</param>
/// <param name="SupplierBidId">The bid.</param>
/// <param name="RfqLineId">The RFQ line.</param>
/// <param name="IsNoBid">Whether the supplier declined to quote the line.</param>
/// <param name="QuotedQuantity">The quoted quantity.</param>
/// <param name="Quantity">The quoted quantity (alias).</param>
/// <param name="UnitPrice">The gross unit price.</param>
/// <param name="DiscountPercent">The discount percentage.</param>
/// <param name="NetUnitPrice">The net unit price.</param>
/// <param name="TaxRate">The tax rate.</param>
/// <param name="LineTotal">The rounded net line total.</param>
/// <param name="LineTotalNet">The net line total.</param>
/// <param name="LeadTimeDays">The lead time in days.</param>
/// <param name="PromisedDeliveryDate">The promised delivery day.</param>
/// <param name="SupplierNotes">The supplier notes.</param>
/// <param name="LineWeightedScore">The weighted score.</param>
/// <param name="IsAwarded">Whether the line won.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response resource.")]
public sealed record RfqBidLineDto(
    Guid Id,
    Guid SupplierBidId,
    Guid RfqLineId,
    bool IsNoBid,
    string QuotedQuantity,
    string Quantity,
    string UnitPrice,
    string DiscountPercent,
    string NetUnitPrice,
    string TaxRate,
    string LineTotal,
    string LineTotalNet,
    int? LeadTimeDays,
    DateOnly? PromisedDeliveryDate,
    string? SupplierNotes,
    string? LineWeightedScore,
    bool IsAwarded);
