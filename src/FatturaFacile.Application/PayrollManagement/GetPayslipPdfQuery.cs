// <copyright file="GetPayslipPdfQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Gets the PDF of a payslip.</summary>
/// <param name="Id">The payslip.</param>
public sealed record GetPayslipPdfQuery(Guid Id) : IQuery<LedgerExportFile>;
