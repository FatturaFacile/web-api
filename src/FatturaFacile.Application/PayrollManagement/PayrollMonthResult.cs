// <copyright file="PayrollMonthResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>A calculated payslip with its lines, not stored yet.</summary>
/// <param name="Payslip">The payslip.</param>
/// <param name="Lines">The lines of the payslip, in print order.</param>
public sealed record PayrollMonthResult(PayrollPayslip Payslip, IReadOnlyList<PayrollPayslipLine> Lines);
