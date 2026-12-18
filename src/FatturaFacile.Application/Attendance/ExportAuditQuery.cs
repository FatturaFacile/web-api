// <copyright file="ExportAuditQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.TimeReports;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>Exports the inspection audit of one labour law: SECO / ArG for Switzerland, LUL / D.Lgs. 66/2003 for Italy.</summary>
/// <param name="Jurisdiction">The labour law, CH or IT.</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="EmployeeId">The person filter.</param>
/// <param name="DepartmentId">The department filter.</param>
/// <param name="Format">The format: csv (default), xlsx, json or pdf.</param>
public sealed record ExportAuditQuery(string? Jurisdiction, DateOnly? From, DateOnly? To, Guid? EmployeeId, Guid? DepartmentId, string? Format) : IQuery<TimeExportFile>;
