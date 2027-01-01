// <copyright file="VendorRatingDistributionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Suppliers per tier.</summary>
/// <param name="A">Tier A.</param>
/// <param name="B">Tier B.</param>
/// <param name="C">Tier C.</param>
/// <param name="Blocked">Blocked.</param>
/// <param name="Unrated">Without a tier.</param>
/// <param name="Total">All suppliers.</param>
public sealed record VendorRatingDistributionDto(
    [property: JsonPropertyName("A")] int A,
    [property: JsonPropertyName("B")] int B,
    [property: JsonPropertyName("C")] int C,
    [property: JsonPropertyName("BLOCKED")] int Blocked,
    [property: JsonPropertyName("UNRATED")] int Unrated,
    int Total);
