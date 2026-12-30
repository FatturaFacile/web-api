// <copyright file="DssBridgeStepDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>A bar of a bridge.</summary>
/// <param name="Key">The step.</param>
/// <param name="Type">total or delta.</param>
/// <param name="Value">The value.</param>
/// <param name="Cumulative">The running total.</param>
public sealed record DssBridgeStepDto(string Key, string Type, decimal Value, decimal Cumulative);
