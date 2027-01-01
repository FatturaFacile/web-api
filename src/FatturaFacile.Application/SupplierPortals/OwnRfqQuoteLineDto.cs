// <copyright file="OwnRfqQuoteLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A line of the own bid.</summary>
/// <param name="RfqLineId">The requested line.</param>
/// <param name="IsNoBid">Not offered.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The price.</param>
/// <param name="DiscountPercent">The discount.</param>
/// <param name="TaxRate">The tax rate.</param>
/// <param name="LineTotal">The total.</param>
/// <param name="LeadTimeDays">The lead time.</param>
/// <param name="MinimumOrderQuantity">The smallest order.</param>
/// <param name="SupplierNotes">The notes.</param>
public sealed record OwnRfqQuoteLineDto(Guid RfqLineId, bool IsNoBid, string Quantity, string UnitPrice, string DiscountPercent, string TaxRate, string LineTotal, int? LeadTimeDays, string? MinimumOrderQuantity, string? SupplierNotes);
