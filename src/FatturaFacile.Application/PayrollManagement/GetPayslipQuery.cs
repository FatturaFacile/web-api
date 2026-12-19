// <copyright file="GetPayslipQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Gets a payslip with its lines.</summary>
/// <param name="Id">The payslip.</param>
public sealed record GetPayslipQuery(Guid Id) : IQuery<PayrollPayslipDto>;
