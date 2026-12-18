// <copyright file="LmAbsenceRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.LeaveManagement;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>The arithmetic of the Italian comporto and the Swiss vacation curtailment, and the country of an employee.</summary>
public static class LmAbsenceRules
{
    /// <summary>The months of the default comporto window.</summary>
    public const int DefaultWindowMonths = 12;

    /// <summary>The sick days of the default comporto ceiling.</summary>
    public const int DefaultMaxDays = 180;

    /// <summary>The statutory vacation days of art. 329a CO.</summary>
    public const decimal StatutoryVacationDays = 20m;

    /// <summary>The months of absence that do not reduce the vacation.</summary>
    public const int DefaultGraceMonths = 1;

    private const int DaysPerMonth = 30;

    private const int MonthsPerYear = 12;

    /// <summary>Gets the country whose rules apply to an employee: the "country" of the metadata, else CHF pay or Swiss nationality mean CH, else IT.</summary>
    /// <param name="employee">The employee.</param>
    /// <returns>CH or IT.</returns>
    public static string CountryOf(Employee employee)
    {
        ArgumentNullException.ThrowIfNull(employee);
        if (MetadataCountry(employee.Metadata) is { } fromMetadata)
        {
            return fromMetadata;
        }

        var swiss = string.Equals(employee.Currency, "CHF", StringComparison.OrdinalIgnoreCase)
            || string.Equals(employee.Nationality, LmCountries.Switzerland, StringComparison.OrdinalIgnoreCase);
        return swiss ? LmCountries.Switzerland : LmCountries.Italy;
    }

    /// <summary>Computes the Italian comporto of an employee.</summary>
    /// <param name="sickAbsences">The sick absences that end inside or after the window: first day, last day and recorded days.</param>
    /// <param name="windowStart">The first day of the window.</param>
    /// <param name="windowMonths">The months of the window.</param>
    /// <param name="maxDays">The sick days allowed in the window.</param>
    /// <param name="applicable">Whether the rule applies to the country.</param>
    /// <returns>The comporto.</returns>
    public static LmComportoDto Comporto(IEnumerable<(DateOnly Start, DateOnly End, decimal Days)> sickAbsences, DateOnly windowStart, int windowMonths, int maxDays, bool applicable)
    {
        ArgumentNullException.ThrowIfNull(sickAbsences);
        var sick = sickAbsences.Sum(a => a.Start >= windowStart ? a.Days : Math.Max(0m, a.End.DayNumber - windowStart.DayNumber + 1));
        var utilization = maxDays > 0 ? decimal.Round(sick / maxDays * 100m, 2, MidpointRounding.AwayFromZero) : 0m;
        var status = ComportoStatus(sick, maxDays, utilization);
        return new LmComportoDto
        {
            Applicable = applicable,
            WindowMonths = windowMonths,
            MaxDays = maxDays,
            SickDaysInWindow = decimal.Round(sick, 2, MidpointRounding.AwayFromZero),
            RemainingDays = Math.Max(0m, decimal.Round(maxDays - sick, 2, MidpointRounding.AwayFromZero)),
            UtilizationPercent = utilization,
            Status = status,
        };
    }

    /// <summary>Computes the Swiss vacation curtailment of art. 329b CO: after the grace months every full month of absence takes a twelfth off.</summary>
    /// <param name="absences">The approved absences that count: first and last day.</param>
    /// <param name="fiscalYear">The year.</param>
    /// <param name="baseEntitlementDays">The vacation days of the year.</param>
    /// <param name="graceMonths">The months of absence that do not reduce the vacation.</param>
    /// <param name="applicable">Whether the rule applies to the country.</param>
    /// <returns>The curtailment.</returns>
    public static LmCurtailmentDto Curtailment(IEnumerable<(DateOnly Start, DateOnly End)> absences, int fiscalYear, decimal baseEntitlementDays, int graceMonths, bool applicable)
    {
        ArgumentNullException.ThrowIfNull(absences);
        var yearStart = new DateOnly(fiscalYear, 1, 1);
        var yearEnd = new DateOnly(fiscalYear, 12, 31);
        var days = 0m;
        foreach (var (start, end) in absences)
        {
            var overlapStart = start > yearStart ? start : yearStart;
            var overlapEnd = end < yearEnd ? end : yearEnd;
            days += Math.Max(0, overlapEnd.DayNumber - overlapStart.DayNumber + 1);
        }

        var whole = (int)Math.Floor(days);
        var reducible = Math.Min(MonthsPerYear, Math.Max(0, (whole / DaysPerMonth) - graceMonths));
        var reduction = decimal.Round(baseEntitlementDays * reducible / MonthsPerYear, 2, MidpointRounding.AwayFromZero);
        return new LmCurtailmentDto
        {
            Applicable = applicable,
            Art329aBaseEntitlementDays = decimal.Round(baseEntitlementDays, 2, MidpointRounding.AwayFromZero),
            GraceMonths = graceMonths,
            QualifyingAbsenceDays = decimal.Round(days, 2, MidpointRounding.AwayFromZero),
            FullAbsenceMonths = whole / DaysPerMonth,
            ReducibleMonths = reducible,
            ReductionFraction = string.Create(CultureInfo.InvariantCulture, $"{reducible}/{MonthsPerYear}"),
            ReductionDays = reduction,
            NetEntitlementDays = Math.Max(0m, decimal.Round(baseEntitlementDays - reduction, 2, MidpointRounding.AwayFromZero)),
            AppliedToLedger = false,
        };
    }

    private static string ComportoStatus(decimal sick, int maxDays, decimal utilization)
    {
        if (sick >= maxDays)
        {
            return "exceeded";
        }

        if (utilization >= 90m)
        {
            return "critical_90";
        }

        return utilization >= 75m ? "warning_75" : "ok";
    }

    private static string? MetadataCountry(string? metadata)
    {
        if (string.IsNullOrWhiteSpace(metadata))
        {
            return null;
        }

        try
        {
            using var document = JsonDocument.Parse(metadata);
            if (document.RootElement.ValueKind == JsonValueKind.Object
                && document.RootElement.TryGetProperty("country", out var country)
                && country.ValueKind == JsonValueKind.String
                && country.GetString()?.ToUpperInvariant() is { } code)
            {
                return LmCountries.All.Contains(code, StringComparer.Ordinal) ? code : null;
            }
        }
        catch (JsonException)
        {
            return null;
        }

        return null;
    }
}
