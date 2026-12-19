// <copyright file="PayrollInputFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The fields of a variable payroll input; the fields that are not sent keep their value.</summary>
public abstract record PayrollInputFields
{
    /// <summary>Gets the longest wage type code.</summary>
    public const int MaximumCodeLength = 6;

    /// <summary>Gets the longest note.</summary>
    public const int MaximumNoteLength = 255;

    /// <summary>Gets the largest quantity, rate or amount, in absolute value.</summary>
    public const decimal MaximumFigure = 1_000_000_000m;

    /// <summary>Gets the employee.</summary>
    public Optional<Guid?> EmployeeId { get; init; }

    /// <summary>Gets the wage type.</summary>
    public Optional<string?> WageTypeCode { get; init; }

    /// <summary>Gets the year; the current one when it is not sent for a new input.</summary>
    public Optional<int?> Year { get; init; }

    /// <summary>Gets the month; the current one when it is not sent for a new input.</summary>
    public Optional<int?> Month { get; init; }

    /// <summary>Gets the quantity (hours or days).</summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>Gets the rate of a unit.</summary>
    public Optional<decimal?> Rate { get; init; }

    /// <summary>Gets the amount; the quantity times the rate when it is not sent.</summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>Gets the note.</summary>
    public Optional<string?> Note { get; init; }
}
