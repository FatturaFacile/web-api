// <copyright file="CorridorPositionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The figures of the tested party and the resulting indicator.</summary>
/// <param name="Revenue">The recharged revenue.</param>
/// <param name="EligibleCost">The eligible cost.</param>
/// <param name="PassthroughCost">The cost recharged at cost.</param>
/// <param name="OperatingProfit">The operating profit.</param>
/// <param name="Value">The indicator.</param>
/// <param name="Status">The position against the range.</param>
public sealed record CorridorPositionDto(string Revenue, string EligibleCost, string PassthroughCost, string OperatingProfit, decimal? Value, string Status);
