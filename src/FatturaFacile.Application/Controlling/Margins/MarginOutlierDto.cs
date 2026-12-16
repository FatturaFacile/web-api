// <copyright file="MarginOutlierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>A value that erodes the margin: it loses money or earns less than half the overall percentage.</summary>
/// <param name="Key">The key.</param>
/// <param name="Label">The label.</param>
/// <param name="NetRevenue">The net revenue.</param>
/// <param name="Margin">The margin.</param>
/// <param name="MarginPercent">The margin over the net revenue.</param>
public sealed record MarginOutlierDto(string Key, string Label, decimal NetRevenue, decimal Margin, decimal MarginPercent);
