// <copyright file="RpWindowRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;
using FluentValidation.Results;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>The rules of the planning window every planning view accepts.</summary>
public static class RpWindowRules
{
    /// <summary>The longest window the computed views accept, in days.</summary>
    public const int MaxDays = 1100;

    private static readonly string[] Granularities = ["week", "day"];

    private static readonly string[] Groupings = ["resource", "department", "cost_center"];

    /// <summary>Checks the window without reading anything.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="window">The window.</param>
    /// <param name="limitSpan">Whether the period is capped at <see cref="MaxDays"/> days.</param>
    public static void Check(ICollection<ValidationFailure> failures, RpWindow window, bool limitSpan)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(window);
        var from = Date(failures, "from", window.From);
        var to = Date(failures, "to", window.To);
        if (from is { } start && to is { } end)
        {
            if (end < start)
            {
                ContractRules.Add(failures, "to", "The to field must be a date after or equal to from.");
            }
            else if (limitSpan && end.DayNumber - start.DayNumber > MaxDays)
            {
                ContractRules.Add(failures, "to", $"The to field must be within {MaxDays.ToString(CultureInfo.InvariantCulture)} days of from.");
            }
        }

        OneOf(failures, "granularity", window.Granularity, Granularities);
        OneOf(failures, "group_by", window.GroupBy, Groupings);
        OneOf(failures, "booking_type", window.BookingType, RpBookingTypes.All);
        RpFilters.Uuid(failures, "department_id", window.DepartmentId);
        RpFilters.Uuid(failures, "project_id", window.ProjectId);
        RpFilters.Uuid(failures, "skill_id", window.SkillId);
        for (var index = 0; index < window.EmployeeIds.Count; index++)
        {
            RpFilters.Uuid(failures, Key(index), window.EmployeeIds[index]);
        }

        Length(failures, "category", window.Category, 60);
        Length(failures, "region", window.Region, 10);
        Length(failures, "municipality", window.Municipality, 120);
        if (!string.IsNullOrEmpty(window.Country) && window.Country.Length != 2)
        {
            ContractRules.Add(failures, "country", "The country field must be 2 characters.");
        }

        if (!string.IsNullOrEmpty(window.Year)
            && !(int.TryParse(window.Year, NumberStyles.None, CultureInfo.InvariantCulture, out var year) && year is >= 2000 and <= 2100))
        {
            ContractRules.Add(failures, "year", "The year field must be between 2000 and 2100.");
        }
    }

    /// <summary>Checks that the employees of the window exist.</summary>
    /// <param name="employees">The employees.</param>
    /// <param name="failures">The failures.</param>
    /// <param name="window">The window.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public static Task CheckLookupsAsync(IRepository<Employee> employees, ICollection<ValidationFailure> failures, RpWindow window, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(employees);
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(window);
        return LookupsAsync(employees, failures, window, cancellationToken);
    }

    private static async Task LookupsAsync(IRepository<Employee> employees, ICollection<ValidationFailure> failures, RpWindow window, CancellationToken cancellationToken)
    {
        for (var index = 0; index < window.EmployeeIds.Count; index++)
        {
            if (RpFilters.Id(window.EmployeeIds[index]) is { } id && !await employees.AnyAsync(e => e.Id == id, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, Key(index), "The selected employee id is invalid.");
            }
        }
    }

    private static string Key(int index) => string.Create(CultureInfo.InvariantCulture, $"employee_id.{index}");

    private static DateOnly? Date(ICollection<ValidationFailure> failures, string field, string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return null;
        }

        var parsed = RpWindow.Date(value);
        if (parsed is null)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must match the format Y-m-d.");
        }

        return parsed;
    }

    private static void OneOf(ICollection<ValidationFailure> failures, string field, string? value, IReadOnlyList<string> allowed)
    {
        if (!string.IsNullOrEmpty(value) && !allowed.Contains(value, StringComparer.Ordinal))
        {
            ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");
        }
    }

    private static void Length(ICollection<ValidationFailure> failures, string field, string? value, int max)
    {
        if (value?.Length > max)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)} characters.");
        }
    }
}
