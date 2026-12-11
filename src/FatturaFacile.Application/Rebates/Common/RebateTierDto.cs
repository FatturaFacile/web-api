// <copyright file="RebateTierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Rebates.Common;

/// <summary>
/// A step of the rebate scale (Laravel "TierResource").
/// </summary>
/// <param name="Id">The tier.</param>
/// <param name="ThresholdAmount">The cumulative volume from which the tier applies.</param>
/// <param name="RatePercent">The rate in percent.</param>
/// <param name="FlatAmount">The flat amount earned on reaching the tier.</param>
public sealed record RebateTierDto(Guid Id, decimal ThresholdAmount, decimal RatePercent, decimal? FlatAmount);
