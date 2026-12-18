// <copyright file="AttReportDay.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Attendance;

namespace FatturaFacile.Application.Attendance;

/// <summary>One evaluated day of an employee, with what a report needs about its punches.</summary>
/// <param name="Sheet">The evaluated day.</param>
/// <param name="Timeline">The work intervals of the day ("08:30&gt;12:30 | 13:30&gt;17:30").</param>
/// <param name="ManualCorrections">How many punches of the day were entered or approved by the personnel office.</param>
public sealed record AttReportDay(AttTimesheet Sheet, string Timeline, int ManualCorrections);
