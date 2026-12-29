// <copyright file="AffiliationRequestDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Network;

/// <summary>A request of affiliation, as seen by the parent body.</summary>
/// <param name="Status">The status.</param>
/// <param name="RequestedAt">When it was made.</param>
public sealed record AffiliationRequestDto(
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("requested_at")] DateTime RequestedAt);
