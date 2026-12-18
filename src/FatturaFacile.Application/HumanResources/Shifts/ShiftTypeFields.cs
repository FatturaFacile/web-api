// <copyright file="ShiftTypeFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>The writable values of a shift type.</summary>
public abstract record ShiftTypeFields
{
    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the category (see <see cref="Domain.HumanResources.ShiftCategories"/>).</summary>
    public Optional<string?> Category { get; init; }

    /// <summary>Gets the local start time, "HH:mm".</summary>
    public Optional<string?> StartTime { get; init; }

    /// <summary>Gets the local end time, "HH:mm".</summary>
    public Optional<string?> EndTime { get; init; }

    /// <summary>Gets the unpaid break, in minutes.</summary>
    public Optional<int?> BreakMinutes { get; init; }

    /// <summary>Gets a value indicating whether the type stands for a paid absence.</summary>
    public Optional<bool?> IsPaidAbsence { get; init; }

    /// <summary>Gets the colour of the board.</summary>
    public Optional<string?> Color { get; init; }

    /// <summary>Gets a value indicating whether the type can be planned.</summary>
    public Optional<bool?> IsActive { get; init; }
}
