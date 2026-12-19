// <copyright file="GetLabourBookQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Downloads the labour book of a payroll run: one row per payslip with its totals, as a PDF.</summary>
/// <param name="Id">The run.</param>
public sealed record GetLabourBookQuery(Guid Id) : IQuery<LedgerExportFile>;
