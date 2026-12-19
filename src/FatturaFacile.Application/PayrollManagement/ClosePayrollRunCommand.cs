// <copyright file="ClosePayrollRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Closes an approved payroll run: its payslips feed the certificates and the statements.</summary>
/// <param name="Id">The run.</param>
public sealed record ClosePayrollRunCommand(Guid Id) : ICommand<PayrollRunDto>, ITransactionalRequest;
