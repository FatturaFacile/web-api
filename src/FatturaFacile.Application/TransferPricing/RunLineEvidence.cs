// <copyright file="RunLineEvidence.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The evidence kept on a run line for the benefit test.</summary>
/// <param name="NatureType">The cost nature.</param>
/// <param name="SourceType">The origin of the cost.</param>
/// <param name="Driver">The allocation driver.</param>
/// <param name="DriverValue">The certified value.</param>
/// <param name="DriverCertifiedBy">Who certified it.</param>
/// <param name="DriverCertifiedAt">When it was certified.</param>
public sealed record RunLineEvidence(
    [property: JsonPropertyName("nature_type")] string NatureType,
    [property: JsonPropertyName("source_type")] string SourceType,
    [property: JsonPropertyName("driver")] string Driver,
    [property: JsonPropertyName("driver_value")] decimal? DriverValue,
    [property: JsonPropertyName("driver_certified_by")] string? DriverCertifiedBy,
    [property: JsonPropertyName("driver_certified_at")] string? DriverCertifiedAt);
