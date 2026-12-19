// <copyright file="CreatePayrollInputCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Records a variable payroll input.</summary>
public sealed record CreatePayrollInputCommand : PayrollInputFields, ICommand<PayrollInputDto>, ITransactionalRequest;
