// <copyright file="PayInstalmentResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Online payment link details returned when initiating payment for a fee instalment.
/// </summary>
/// <param name="Url">The hosted payment URL.</param>
/// <param name="Amount">The payable amount.</param>
/// <param name="ExpiresAt">The link expiration timestamp.</param>
public sealed record PayInstalmentResultDto(
    [property: JsonPropertyName("url")] string Url,
    [property: JsonPropertyName("amount")] decimal Amount,
    [property: JsonPropertyName("expires_at")] DateTime? ExpiresAt);
