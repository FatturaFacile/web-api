// <copyright file="RebateScaleStepDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Rebates.Common;

/// <summary>
/// A step of the scale with the upper bound of its band.
/// </summary>
/// <param name="ThresholdAmount">The cumulative volume from which the step applies.</param>
/// <param name="MaxThreshold">The threshold of the next step, or <see langword="null"/> at the top.</param>
/// <param name="RatePercent">The rate in percent.</param>
/// <param name="FlatAmount">The flat amount earned on reaching the step.</param>
public sealed record RebateScaleStepDto(
    decimal ThresholdAmount,
    decimal? MaxThreshold,
    decimal RatePercent,
    decimal? FlatAmount);
