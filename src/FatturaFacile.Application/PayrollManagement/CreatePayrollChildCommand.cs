// <copyright file="CreatePayrollChildCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Records a child of an employee.</summary>
public sealed record CreatePayrollChildCommand : PayrollEmployeeChildFields, ICommand<PayrollEmployeeChildDto>, ITransactionalRequest;
