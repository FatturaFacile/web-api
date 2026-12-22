// <copyright file="MemberCardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Digital membership card and signed QR payload for a member.
/// </summary>
/// <param name="MembershipId">The current membership identifier, if any.</param>
/// <param name="CardNumber">The issued card number, if any.</param>
/// <param name="Status">The membership status, if any.</param>
/// <param name="ValidTo">The membership expiration date (yyyy-MM-dd), if any.</param>
/// <param name="Qr">The signed QR payload text, if both membership and QR credential exist.</param>
public sealed record MemberCardDto(
    [property: JsonPropertyName("membership_id")] Guid? MembershipId,
    [property: JsonPropertyName("card_number")] string? CardNumber,
    [property: JsonPropertyName("status")] string? Status,
    [property: JsonPropertyName("valid_to")] string? ValidTo,
    [property: JsonPropertyName("qr")] string? Qr);
