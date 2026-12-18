// <copyright file="ExportLulQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.TimeReports;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>Exports the Italian monthly attendance matrix (Libro Unico del Lavoro).</summary>
/// <param name="Month">The month, "yyyy-MM".</param>
/// <param name="EmployeeId">The person filter.</param>
/// <param name="DepartmentId">The department filter.</param>
/// <param name="Format">The format: csv (default), xlsx, json or pdf.</param>
public sealed record ExportLulQuery(string? Month, Guid? EmployeeId, Guid? DepartmentId, string? Format) : IQuery<TimeExportFile>;
