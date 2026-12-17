// <copyright file="RemoteWorkLogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.CrossBorder;

/// <summary>A remote work entry.</summary>
public sealed record RemoteWorkLogDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the day.</summary>
    public DateOnly WorkDate { get; init; }

    /// <summary>Gets the part of the day.</summary>
    public decimal DayFraction { get; init; }

    /// <summary>Gets the source.</summary>
    public string Source { get; init; } = string.Empty;

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
