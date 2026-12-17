// <copyright file="WorkingCalendarRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.ProductionMasterData.WorkingCalendars;

/// <summary>The rules of the calendar forms.</summary>
public static class WorkingCalendarRules
{
    /// <summary>Checks the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="creating">Whether the calendar is new.</param>
    public static void Check(ICollection<ValidationFailure> failures, WorkingCalendarFields body, bool creating)
    {
        ArgumentNullException.ThrowIfNull(body);
        var required = creating ? Presence.Required : Presence.RequiredWhenSent;
        ContractRules.Text(failures, "code", body.Code, required, 50);
        ContractRules.Text(failures, "name", body.Name, required, 200);
        if (body.Timezone.HasValue && !(body.Timezone.Value is { Length: <= 64 } zone && TimeZoneInfo.TryFindSystemTimeZoneById(zone, out _)))
        {
            MasterDataRules.Invalid(failures, "timezone");
        }

        if (body.CountryCode.HasValue && body.CountryCode.Value?.ToUpperInvariant() is not ("CH" or "IT"))
        {
            MasterDataRules.Invalid(failures, "country_code");
        }

        if (body.RegionCode.Value is { } region && !(region.Length is 2 or 3 && region.All(char.IsAsciiLetter)))
        {
            MasterDataRules.Invalid(failures, "region_code");
        }

        // ponytail: there is no HR holiday calendar table; reject the id instead of storing it unchecked.
        if (body.InheritHolidayCalendarId.Value is not null)
        {
            MasterDataRules.Invalid(failures, "inherit_holiday_calendar_id");
        }

        CheckShifts(failures, body.Shifts.Value ?? []);
        CheckClosures(failures, body.Closures.Value ?? []);
    }

    /// <summary>Refuses a code already in use.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="calendars">The calendars.</param>
    /// <param name="code">The code sent.</param>
    /// <param name="id">The calendar being changed, or null.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public static Task CheckCodeAsync(
        ICollection<ValidationFailure> failures,
        IRepository<ManufacturingWorkingCalendar> calendars,
        string? code,
        Guid? id,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(calendars);
        return CheckCodeCoreAsync(failures, calendars, code, id, cancellationToken);
    }

    private static async Task CheckCodeCoreAsync(
        ICollection<ValidationFailure> failures,
        IRepository<ManufacturingWorkingCalendar> calendars,
        string? code,
        Guid? id,
        CancellationToken cancellationToken)
    {
        if (code is not null && await calendars.AnyAsync(c => c.Code == code && c.Id != id, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "code", "The code has already been taken.");
        }

    }

    private static bool IsTime(string? value) => TimeOnly.TryParseExact(value, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);

    private static void CheckShifts(ICollection<ValidationFailure> failures, IReadOnlyList<CalendarShiftInput> lines)
    {
        if (lines.Count > 60 || lines.Select(l => (l.DayOfWeek.Value, l.ShiftCode.Value)).Distinct().Take(lines.Count + 1).Count() != lines.Count)
        {
            MasterDataRules.Invalid(failures, "shifts");
        }

        for (var index = 0; index < lines.Count; index++)
        {
            var line = lines[index];
            var prefix = string.Create(CultureInfo.InvariantCulture, $"shifts.{index}.");
            MasterDataRules.Range(failures, prefix + "day_of_week", line.DayOfWeek, Presence.Required, 1, 7);
            ContractRules.Text(failures, prefix + "shift_code", line.ShiftCode, Presence.Required, 30);
            MasterDataRules.Range(failures, prefix + "break_minutes", line.BreakMinutes, Presence.Optional, 0, 720);
            ContractRules.Amount(failures, prefix + "labor_multiplier", line.LaborMultiplier, Presence.Optional, 0m, 10m);
            if (!IsTime(line.StartTime.Value))
            {
                MasterDataRules.Invalid(failures, prefix + "start_time");
            }

            if (!IsTime(line.EndTime.Value))
            {
                MasterDataRules.Invalid(failures, prefix + "end_time");
            }
        }
    }

    private static void CheckClosures(ICollection<ValidationFailure> failures, IReadOnlyList<CalendarClosureInput> lines)
    {
        if (lines.Count > 200)
        {
            MasterDataRules.Invalid(failures, "closures");
        }

        for (var index = 0; index < lines.Count; index++)
        {
            var line = lines[index];
            var prefix = string.Create(CultureInfo.InvariantCulture, $"closures.{index}.");
            if (line.StartsOn.Value is not { } first)
            {
                MasterDataRules.Invalid(failures, prefix + "starts_on");
            }
            else if (line.EndsOn.Value is not { } last || last < first)
            {
                MasterDataRules.Invalid(failures, prefix + "ends_on");
            }

            ContractRules.Text(failures, prefix + "reason", line.Reason, Presence.Optional, 200);
        }
    }
}
