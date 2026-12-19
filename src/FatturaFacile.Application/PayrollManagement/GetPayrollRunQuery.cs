// <copyright file="GetPayrollRunQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Gets a payroll run with its payslips and trail.</summary>
/// <param name="Id">The run.</param>
public sealed record GetPayrollRunQuery(Guid Id) : IQuery<PayrollRunDto>;
