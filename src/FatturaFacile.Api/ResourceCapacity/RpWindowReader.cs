// <copyright file="RpWindowReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ResourceCapacity;

namespace FatturaFacile.Api.ResourceCapacity;

/// <summary>Reads the planning window of a query string.</summary>
public static class RpWindowReader
{
    /// <summary>Reads the window; "employee_id" may be sent once or as "employee_id[]".</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The window.</returns>
    public static RpWindow Read(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new RpWindow
        {
            From = Text(query, "from"),
            To = Text(query, "to"),
            Granularity = Text(query, "granularity"),
            GroupBy = Text(query, "group_by"),
            DepartmentId = Text(query, "department_id"),
            EmployeeIds = [.. Values(query, "employee_id"), .. Values(query, "employee_id[]")],
            ProjectId = Text(query, "project_id"),
            BookingType = Text(query, "booking_type"),
            SkillId = Text(query, "skill_id"),
            Category = Text(query, "category"),
            Country = Text(query, "country"),
            Region = Text(query, "region"),
            Municipality = Text(query, "municipality"),
            Year = Text(query, "year"),
        };
    }

    private static string? Text(IQueryCollection query, string key) => query[key].ToString() is { Length: > 0 } value ? value : null;

    private static IEnumerable<string> Values(IQueryCollection query, string key) =>
        query[key].Where(v => !string.IsNullOrEmpty(v)).Select(v => v!);
}
