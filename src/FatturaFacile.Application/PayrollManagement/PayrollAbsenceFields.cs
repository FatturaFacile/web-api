// <copyright file="PayrollAbsenceFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The fields of the body that creates or changes an absence; the values that are not sent stay as they are.</summary>
public abstract record PayrollAbsenceFields
{
    /// <summary>Gets the longest note.</summary>
    public const int MaximumNoteLength = 255;

    /// <summary>Gets the employee.</summary>
    public Optional<Guid?> EmployeeId { get; init; }

    /// <summary>Gets the kind of absence.</summary>
    public Optional<string?> AbsenceType { get; init; }

    /// <summary>Gets the first day.</summary>
    public Optional<DateOnly?> StartDate { get; init; }

    /// <summary>Gets the last day.</summary>
    public Optional<DateOnly?> EndDate { get; init; }

    /// <summary>Gets the part of the working time missed, in percent; the whole time when it is not sent for a new absence.</summary>
    public Optional<decimal?> Percent { get; init; }

    /// <summary>Gets the note.</summary>
    public Optional<string?> Note { get; init; }
}
