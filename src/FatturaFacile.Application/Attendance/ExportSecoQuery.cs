// <copyright file="ExportSecoQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.TimeReports;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>Exports the SECO / OLL 1 inspection audit of Switzerland with the weekly totals and the rectification log.</summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="EmployeeId">The person filter.</param>
/// <param name="DepartmentId">The department filter.</param>
/// <param name="Format">The format: csv (default), xlsx, json or pdf.</param>
public sealed record ExportSecoQuery(DateOnly? From, DateOnly? To, Guid? EmployeeId, Guid? DepartmentId, string? Format) : IQuery<TimeExportFile>;
