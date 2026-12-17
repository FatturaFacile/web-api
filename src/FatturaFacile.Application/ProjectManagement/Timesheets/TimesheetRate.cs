// <copyright file="TimesheetRate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>The hourly figures of one person on one day.</summary>
/// <param name="Cost">The hourly cost.</param>
/// <param name="Charge">The hourly charge.</param>
/// <param name="Role">The role that priced the hours.</param>
public sealed record TimesheetRate(decimal Cost, decimal Charge, string? Role);
