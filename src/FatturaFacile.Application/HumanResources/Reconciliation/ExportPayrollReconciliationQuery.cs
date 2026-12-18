// <copyright file="ExportPayrollReconciliationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.TimeReports;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>Exports a locked payroll month from its snapshot.</summary>
/// <param name="Year">The year.</param>
/// <param name="Month">The month.</param>
/// <param name="Format">The format (see <see cref="ReconciliationFormats"/>).</param>
/// <param name="Jurisdiction">Only the employees of this jurisdiction (CH, IT or all).</param>
public sealed record ExportPayrollReconciliationQuery(int Year, int Month, string? Format, string? Jurisdiction) : IRequest<TimeExportFile>;
