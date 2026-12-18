// <copyright file="ListCorrectionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>Lists the correction requests: the own ones, or every one for the personnel office.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="EmployeeId">The person filter.</param>
/// <param name="Status">The status filter.</param>
public sealed record ListCorrectionsQuery(GridRequest Grid, Guid? EmployeeId, string? Status) : IQuery<GridResult<AttCorrectionDto>>;
