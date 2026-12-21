// <copyright file="AreaAddressInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Structured address payload for updating contact details in the member area.
/// </summary>
/// <param name="Street">The street name.</param>
/// <param name="HouseNumber">The optional house number.</param>
/// <param name="PostalCode">The postal code.</param>
/// <param name="City">The city name.</param>
/// <param name="StateCanton">The optional province or canton code.</param>
public sealed record AreaAddressInput(
    [property: JsonPropertyName("street")] string? Street,
    [property: JsonPropertyName("house_number")] string? HouseNumber,
    [property: JsonPropertyName("postal_code")] string? PostalCode,
    [property: JsonPropertyName("city")] string? City,
    [property: JsonPropertyName("state_canton")] string? StateCanton);
