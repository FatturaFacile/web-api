// <copyright file="FxEffectivenessSplit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Pricing;

/// <summary>The split of the cumulative fair value of a derivative into its effective and ineffective portion.</summary>
/// <param name="Effective">The effective portion.</param>
/// <param name="Ineffective">The ineffective portion.</param>
/// <param name="OffsetRatio">The dollar-offset ratio in percent, or <see langword="null"/> when there is no hypothetical derivative.</param>
/// <param name="WithinCorridor">Whether the ratio lies in the 80 to 125 percent corridor, or <see langword="null"/> when it is not computed.</param>
public sealed record FxEffectivenessSplit(decimal Effective, decimal Ineffective, decimal? OffsetRatio, bool? WithinCorridor);
