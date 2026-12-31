// <copyright file="WorkflowHolidayDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Calendars;

/// <summary>A holiday of a business calendar.</summary>
public sealed record WorkflowHolidayDto
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the day.</summary>
    public DateOnly HolidayDate { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the kind.</summary>
    public string HolidayType { get; init; } = string.Empty;

    /// <summary>Gets the region.</summary>
    public string? Region { get; init; }
}
