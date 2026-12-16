// <copyright file="FxSensitivityPosition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Sensitivity;

/// <summary>The position of a foreign currency the sensitivity simulation shocks.</summary>
/// <param name="NetExposure">The net exposure over the horizon.</param>
/// <param name="ForwardPosition">The signed position of the active hedges.</param>
/// <param name="ToReportingRate">The rate that converts one unit into the reporting currency.</param>
/// <param name="OperatingMargin">The gross margin of the last twelve months in the currency.</param>
/// <param name="HedgeRatio">The hedge ratio in percent, or <see langword="null"/> when there is no exposure.</param>
public sealed record FxSensitivityPosition(decimal NetExposure, decimal ForwardPosition, decimal ToReportingRate, decimal OperatingMargin, decimal? HedgeRatio);
