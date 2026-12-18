// <copyright file="LmHolidayCalendarDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>A holiday calendar as returned to clients.</summary>
public sealed record LmHolidayCalendarDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the country.</summary>
    public string Country { get; init; } = string.Empty;

    /// <summary>Gets the canton or province.</summary>
    public string? CantonOrProvinceCode { get; init; }

    /// <summary>Gets the municipality.</summary>
    public string? MunicipalityName { get; init; }

    /// <summary>Gets the day of the patron saint (MM-DD).</summary>
    public string? MunicipalityPatronSaintDate { get; init; }

    /// <summary>Gets the patron saint.</summary>
    public string? MunicipalityPatronSaintName { get; init; }

    /// <summary>Gets the year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the Sunday holiday rule.</summary>
    public string SundayHolidayRule { get; init; } = string.Empty;

    /// <summary>Gets the holidays.</summary>
    public IReadOnlyList<LmHolidayEntryDto> Holidays { get; init; } = [];

    /// <summary>Gets the working days.</summary>
    public IReadOnlyList<string> WorkingDays { get; init; } = [];

    /// <summary>Gets a value indicating whether the calendar is used.</summary>
    public bool IsActive { get; init; }
}
