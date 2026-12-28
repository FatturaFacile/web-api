// <copyright file="YearEndEvidence.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Why a year-end adjustment has its amount.</summary>
/// <param name="Indicator">The indicator.</param>
/// <param name="Adjustment">The adjustment to the median.</param>
/// <param name="Ytd">The position it corrects.</param>
public sealed record YearEndEvidence(
    [property: JsonPropertyName("indicator")] string Indicator,
    [property: JsonPropertyName("adjustment")] CorridorAdjustmentDto Adjustment,
    [property: JsonPropertyName("ytd")] CorridorPositionDto Ytd);
