// <copyright file="CorridorAdjustmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The year-end adjustment that brings an indicator to the median.</summary>
/// <param name="Target">The median.</param>
/// <param name="RequiredRevenue">The revenue that reaches it.</param>
/// <param name="AdjustmentAmount">The difference to charge (positive) or credit (negative).</param>
/// <param name="Direction">"TRUE_UP", "TRUE_DOWN" or "NONE".</param>
public sealed record CorridorAdjustmentDto(decimal Target, string RequiredRevenue, string AdjustmentAmount, string Direction);
