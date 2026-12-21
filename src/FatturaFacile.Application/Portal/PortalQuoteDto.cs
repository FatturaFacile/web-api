// <copyright file="PortalQuoteDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Portal;

/// <summary>
/// Customer portal quote representation (Laravel "PortalQuoteResource").
/// </summary>
/// <param name="Id">The quote identifier.</param>
/// <param name="QuoteNumber">The quote number.</param>
/// <param name="Date">The quote date.</param>
/// <param name="ValidUntil">The validity expiration date, if any.</param>
/// <param name="Currency">The ISO 4217 currency code.</param>
/// <param name="TotalNet">The net total.</param>
/// <param name="TotalTax">The VAT total.</param>
/// <param name="TotalGross">The gross total.</param>
/// <param name="Status">The workflow status.</param>
/// <param name="IsAccepted">Whether the quote is accepted.</param>
/// <param name="IsRejected">Whether the quote is rejected.</param>
/// <param name="SignedBy">The signer name, if signed.</param>
/// <param name="SignedAt">The signing timestamp, if signed.</param>
/// <param name="Notes">The quote notes.</param>
/// <param name="CustomText">The custom text.</param>
/// <param name="Items">The quote lines, when loaded.</param>
public sealed record PortalQuoteDto(
    Guid Id,
    string QuoteNumber,
    DateOnly Date,
    DateOnly? ValidUntil,
    string Currency,
    decimal TotalNet,
    decimal TotalTax,
    decimal TotalGross,
    string Status,
    bool IsAccepted,
    bool IsRejected,
    string? SignedBy,
    DateTime? SignedAt,
    string? Notes,
    string? CustomText,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<PortalQuoteItemDto>? Items = null);
