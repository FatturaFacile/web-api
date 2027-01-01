// <copyright file="OwnRfqQuoteDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The own bid; other bids are never shown.</summary>
/// <param name="Id">The bid.</param>
/// <param name="QuoteReference">The reference of the supplier.</param>
/// <param name="QuoteDate">The date.</param>
/// <param name="ValidUntil">The validity.</param>
/// <param name="LeadTimeDays">The longest lead time.</param>
/// <param name="TotalAmount">The total.</param>
/// <param name="Currency">The currency.</param>
/// <param name="PaymentTermsDays">The payment terms.</param>
/// <param name="Incoterms">The delivery terms.</param>
/// <param name="GeneralNotes">The notes.</param>
/// <param name="AttachmentName">The attached file.</param>
/// <param name="Status">draft, submitted, revised...</param>
/// <param name="Lines">The lines.</param>
public sealed record OwnRfqQuoteDto(Guid Id, string? QuoteReference, DateOnly QuoteDate, DateOnly? ValidUntil, int? LeadTimeDays, string TotalAmount, string Currency, int PaymentTermsDays, string? Incoterms, string? GeneralNotes, string? AttachmentName, string Status, IReadOnlyList<OwnRfqQuoteLineDto> Lines);
