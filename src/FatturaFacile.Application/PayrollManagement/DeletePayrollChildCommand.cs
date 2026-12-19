// <copyright file="DeletePayrollChildCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Deletes the child of an employee (soft delete).</summary>
/// <param name="Id">The child.</param>
public sealed record DeletePayrollChildCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
