// <copyright file="ShiftFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>The writable values of a shift: the rest comes from the shift type and from the employee.</summary>
public abstract record ShiftFields
{
    /// <summary>Gets the employee (the personnel record).</summary>
    public Optional<Guid?> EmployeeId { get; init; }

    /// <summary>Gets the shift type.</summary>
    public Optional<Guid?> ShiftTypeId { get; init; }

    /// <summary>Gets the local day.</summary>
    public Optional<DateOnly?> WorkDate { get; init; }

    /// <summary>Gets the note.</summary>
    public Optional<string?> Note { get; init; }
}
