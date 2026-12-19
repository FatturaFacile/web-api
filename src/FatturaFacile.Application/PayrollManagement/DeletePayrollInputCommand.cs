// <copyright file="DeletePayrollInputCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Deletes a variable payroll input (soft delete).</summary>
/// <param name="Id">The input.</param>
public sealed record DeletePayrollInputCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
