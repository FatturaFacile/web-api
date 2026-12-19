// <copyright file="ListStaffingThresholdsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Lists the minimum staffing thresholds of the departments.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListStaffingThresholdsQuery(GridRequest Grid) : IRequest<GridResult<LmStaffingThresholdDto>>;
