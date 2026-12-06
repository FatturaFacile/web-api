// <copyright file="RfqLegacyQuoteLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// A line of a legacy supplier quote (Laravel "SupplierQuoteResource").
/// </summary>
/// <param name="Id">The line identifier.</param>
/// <param name="RfqLineId">The RFQ line.</param>
/// <param name="Quantity">The quoted quantity.</param>
/// <param name="UnitPrice">The unit price.</param>
/// <param name="TaxRate">The tax rate in percent.</param>
/// <param name="LineTotal">The line total.</param>
/// <param name="LeadTimeDays">The lead time in days.</param>
public sealed record RfqLegacyQuoteLineDto(Guid Id, Guid RfqLineId, string Quantity, string UnitPrice, string TaxRate, string LineTotal, int? LeadTimeDays);
