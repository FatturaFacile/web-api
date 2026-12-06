// <copyright file="RfqLegacyQuoteDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// A supplier quote recorded by the buyer (Laravel "SupplierQuoteResource").
/// </summary>
/// <param name="Id">The quote identifier.</param>
/// <param name="RfqId">The RFQ.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="QuoteReference">The supplier reference.</param>
/// <param name="QuoteDate">The day of the quote.</param>
/// <param name="ValidUntil">The last day the quote is valid.</param>
/// <param name="Currency">The currency.</param>
/// <param name="LeadTimeDays">The lead time in days.</param>
/// <param name="Status">The status.</param>
/// <param name="TotalAmount">The total.</param>
/// <param name="Lines">The lines.</param>
public sealed record RfqLegacyQuoteDto(
    Guid Id,
    Guid RfqId,
    Guid SupplierId,
    string? QuoteReference,
    DateOnly QuoteDate,
    DateOnly? ValidUntil,
    string Currency,
    int? LeadTimeDays,
    string Status,
    string TotalAmount,
    IReadOnlyList<RfqLegacyQuoteLineDto> Lines);
