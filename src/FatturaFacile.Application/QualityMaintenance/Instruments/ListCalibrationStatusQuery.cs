// <copyright file="ListCalibrationStatusQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Instruments;

/// <summary>Lists the instruments by calibration situation.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">calibrated, due_soon, overdue or out_of_service.</param>
/// <param name="Search">A part of the code or name.</param>
public sealed record ListCalibrationStatusQuery(GridRequest Grid, string? Status, string? Search) : IRequest<GridResult<CalibrationStatusDto>>;
