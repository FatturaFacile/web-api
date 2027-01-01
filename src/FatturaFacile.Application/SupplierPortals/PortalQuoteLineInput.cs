// <copyright file="PortalQuoteLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A priced line of a simple quote.</summary>
/// <param name="RfqLineId">The requested line.</param>
/// <param name="UnitPrice">The price.</param>
/// <param name="Quantity">The quantity; the requested one when empty.</param>
/// <param name="TaxRate">The tax rate.</param>
/// <param name="LeadTimeDays">The lead time.</param>
public sealed record PortalQuoteLineInput(Guid RfqLineId, decimal? UnitPrice, decimal? Quantity, decimal? TaxRate, int? LeadTimeDays);
