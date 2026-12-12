// <copyright file="FefoShortfallDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// What a plan could not cover and why.
/// </summary>
/// <param name="Requested">The quantity that was asked (four decimals).</param>
/// <param name="Shortage">The quantity that cannot be covered (four decimals).</param>
/// <param name="PhysicalAvailable">The quantity on the shelves that is not held (four decimals).</param>
/// <param name="CompliantAvailable">The part of it that can be shipped (four decimals).</param>
/// <param name="Excluded">The quantity that cannot be shipped, by reason (four decimals).</param>
/// <param name="BlockedByShelfLife">Whether stock exists that fails the minimum residual shelf life.</param>
public sealed record FefoShortfallDto(
    string Requested,
    [property: JsonPropertyName("short")] string Shortage,
    string PhysicalAvailable,
    string CompliantAvailable,
    IReadOnlyDictionary<string, string> Excluded,
    bool BlockedByShelfLife);
