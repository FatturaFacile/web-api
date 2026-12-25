// <copyright file="RunWaterfallStepDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>A step of the cost base waterfall.</summary>
/// <param name="Key">The figure.</param>
/// <param name="Amount">The amount.</param>
public sealed record RunWaterfallStepDto(string Key, string Amount);
