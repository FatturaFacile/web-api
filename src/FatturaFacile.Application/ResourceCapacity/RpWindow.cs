// <copyright file="RpWindow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>The planning window of a request: the period and the filters every planning view shares, as sent.</summary>
public sealed record RpWindow
{
    /// <summary>Gets the first day, Y-m-d.</summary>
    public string? From { get; init; }

    /// <summary>Gets the last day, Y-m-d.</summary>
    public string? To { get; init; }

    /// <summary>Gets the granularity, week or day.</summary>
    public string? Granularity { get; init; }

    /// <summary>Gets the grouping, resource, department or cost_center.</summary>
    public string? GroupBy { get; init; }

    /// <summary>Gets the department.</summary>
    public string? DepartmentId { get; init; }

    /// <summary>Gets the employees.</summary>
    public IReadOnlyList<string> EmployeeIds { get; init; } = [];

    /// <summary>Gets the project.</summary>
    public string? ProjectId { get; init; }

    /// <summary>Gets the booking type.</summary>
    public string? BookingType { get; init; }

    /// <summary>Gets the skill.</summary>
    public string? SkillId { get; init; }

    /// <summary>Gets the category.</summary>
    public string? Category { get; init; }

    /// <summary>Gets the country.</summary>
    public string? Country { get; init; }

    /// <summary>Gets the region.</summary>
    public string? Region { get; init; }

    /// <summary>Gets the municipality.</summary>
    public string? Municipality { get; init; }

    /// <summary>Gets the year.</summary>
    public string? Year { get; init; }

    /// <summary>Parses a Y-m-d date.</summary>
    /// <param name="value">The raw value.</param>
    /// <returns>The date, or null when absent or not a date.</returns>
    public static DateOnly? Date(string? value) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date : null;

    /// <summary>The first day, or a default.</summary>
    /// <param name="fallback">The default.</param>
    /// <returns>The day.</returns>
    public DateOnly FromOr(DateOnly fallback) => Date(From) ?? fallback;

    /// <summary>The last day, or a default.</summary>
    /// <param name="fallback">The default.</param>
    /// <returns>The day.</returns>
    public DateOnly ToOr(DateOnly fallback) => Date(To) ?? fallback;

    /// <summary>The employees as identifiers.</summary>
    /// <returns>The identifiers, null when none were sent.</returns>
    public IReadOnlyList<Guid>? Employees() =>
        EmployeeIds.Count == 0 ? null : [.. EmployeeIds.Select(id => Guid.TryParse(id, out var parsed) ? parsed : Guid.Empty).Where(id => id != Guid.Empty)];
}
