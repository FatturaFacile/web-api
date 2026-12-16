// <copyright file="MarginCurvePointDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>A point of the Pareto curve.</summary>
/// <param name="Key">The key.</param>
/// <param name="Label">The label.</param>
/// <param name="NetRevenue">The net revenue.</param>
/// <param name="CumulativeShare">The cumulative share of the net revenue.</param>
/// <param name="AbcClass">The class.</param>
public sealed record MarginCurvePointDto(string Key, string Label, decimal NetRevenue, decimal CumulativeShare, string AbcClass);
