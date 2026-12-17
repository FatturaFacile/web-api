// <copyright file="RehireEmployeeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Employees;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Lifecycle;

/// <summary>Rehires a former employee and opens a new contract.</summary>
public sealed record RehireEmployeeCommand : ICommand<EmployeeDto>, ITransactionalRequest
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the gross annual salary, the previous one when left out.</summary>
    public Optional<decimal?> NewBaseAnnualSalary { get; init; }

    /// <summary>Gets the rehire date.</summary>
    public Optional<DateOnly?> RehireDate { get; init; }
}
