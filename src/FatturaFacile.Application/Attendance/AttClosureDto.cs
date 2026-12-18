// <copyright file="AttClosureDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>The monthly closure of an employee.</summary>
public sealed record AttClosureDto
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the person.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the month.</summary>
    public int Month { get; init; }

    /// <summary>Gets the labour regime.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the totals of the month.</summary>
    public System.Text.Json.JsonElement Totals { get; init; }

    /// <summary>Gets the payload for the payroll.</summary>
    public System.Text.Json.JsonElement PayrollPayload { get; init; }

    /// <summary>Gets who closed the month.</summary>
    public Guid? ClosedByUserId { get; init; }

    /// <summary>Gets the instant of the closing.</summary>
    public string ClosedAt { get; init; } = string.Empty;
}
