// <copyright file="CompleteProbationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Employees;

/// <summary>Confirms an employee at the end of the probation period.</summary>
/// <param name="Id">The employee.</param>
/// <param name="ConfirmationDate">The confirmation date, today when missing.</param>
public sealed record CompleteProbationCommand(Guid Id, DateOnly? ConfirmationDate) : ICommand<EmployeeDto>, ITransactionalRequest;
