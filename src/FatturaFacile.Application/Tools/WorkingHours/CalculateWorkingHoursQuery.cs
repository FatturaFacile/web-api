// <copyright file="CalculateWorkingHoursQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Tools.WorkingHours;

/// <summary>Calculates a timesheet; nothing is stored.</summary>
/// <param name="Input">The timesheet.</param>
public sealed record CalculateWorkingHoursQuery(WorkingHoursInput Input) : IRequest<WorkingHoursDto>;
