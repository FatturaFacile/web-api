// <copyright file="ExportWorkingHoursQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using MediatR;

namespace FatturaFacile.Application.Tools.WorkingHours;

/// <summary>Prints a timesheet as a PDF with signature lines.</summary>
/// <param name="Input">The timesheet.</param>
public sealed record ExportWorkingHoursQuery(WorkingHoursInput Input) : IRequest<LedgerExportFile>;
