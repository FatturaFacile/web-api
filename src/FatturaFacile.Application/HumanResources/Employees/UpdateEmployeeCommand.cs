// <copyright file="UpdateEmployeeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Employees;

/// <summary>Changes the personal data of an employee.</summary>
public sealed record UpdateEmployeeCommand : ICommand<EmployeeDto>, ITransactionalRequest
{
    /// <summary>Gets the employee.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the first name.</summary>
    public Optional<string?> FirstName { get; init; }

    /// <summary>Gets the last name.</summary>
    public Optional<string?> LastName { get; init; }

    /// <summary>Gets the telephone number.</summary>
    public Optional<string?> Phone { get; init; }

    /// <summary>Gets the private e-mail address.</summary>
    public Optional<string?> PersonalEmail { get; init; }

    /// <summary>Gets the emergency contact.</summary>
    public Optional<JsonElement?> EmergencyContact { get; init; }

    /// <summary>Gets the free metadata.</summary>
    public Optional<JsonElement?> Metadata { get; init; }

    /// <summary>Gets the EU, EEA or Swiss citizenship flag.</summary>
    public Optional<bool?> IsEuEeaChCitizen { get; init; }
}
