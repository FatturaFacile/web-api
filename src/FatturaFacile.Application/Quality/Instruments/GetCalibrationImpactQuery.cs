// <copyright file="GetCalibrationImpactQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.Instruments;

/// <summary>Lists the SPC samples measured since the previous calibration.</summary>
/// <param name="CalibrationId">The calibration.</param>
public sealed record GetCalibrationImpactQuery(Guid CalibrationId) : IRequest<CalibrationImpactDto>;
