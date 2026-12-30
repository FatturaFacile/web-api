// <copyright file="AreaReceiptDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.MemberRecords;

/// <summary>A receipt of a member.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Number">The number.</param>
/// <param name="Kind">The kind.</param>
/// <param name="IssuedOn">The issue date.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Description">The description.</param>
/// <param name="CancelledAt">The cancellation time.</param>
public sealed record AreaReceiptDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("number")] string Number,
    [property: JsonPropertyName("kind")] string Kind,
    [property: JsonPropertyName("issued_on")] DateOnly IssuedOn,
    [property: JsonPropertyName("amount")] decimal Amount,
    [property: JsonPropertyName("description")] string Description,
    [property: JsonPropertyName("cancelled_at")] DateTime? CancelledAt);
