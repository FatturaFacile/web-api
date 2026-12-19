// <copyright file="ApprovePayrollRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Approves a calculated payroll run.</summary>
/// <param name="Id">The run.</param>
public sealed record ApprovePayrollRunCommand(Guid Id) : ICommand<PayrollRunDto>, ITransactionalRequest;
