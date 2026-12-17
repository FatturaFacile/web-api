// <copyright file="DeleteEmployeeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Employees;

/// <summary>Archives an employee record.</summary>
/// <param name="Id">The employee.</param>
public sealed record DeleteEmployeeCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
