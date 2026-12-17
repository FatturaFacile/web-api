// <copyright file="WorkingCalendarWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionMasterData.WorkingCalendars;

/// <summary>Writes a validated calendar form.</summary>
/// <param name="calendars">The calendars.</param>
/// <param name="shifts">The shifts.</param>
/// <param name="closures">The shutdowns.</param>
/// <param name="store">The calendar parts.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class WorkingCalendarWriter(
    IRepository<ManufacturingWorkingCalendar> calendars,
    IRepository<ManufacturingCalendarShift> shifts,
    IRepository<ManufacturingCalendarClosure> closures,
    WorkingCalendarStore store,
    IUnitOfWork unitOfWork)
{
    /// <summary>Applies the sent fields, saves and returns the view.</summary>
    /// <param name="calendar">The new or tracked calendar.</param>
    /// <param name="body">The fields.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<WorkingCalendarDto> SaveAsync(ManufacturingWorkingCalendar calendar, WorkingCalendarFields body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(calendar);
        ArgumentNullException.ThrowIfNull(body);
        return SaveCoreAsync(calendar, body, cancellationToken);
    }

    private async Task<WorkingCalendarDto> SaveCoreAsync(ManufacturingWorkingCalendar calendar, WorkingCalendarFields body, CancellationToken cancellationToken)
    {
        calendar.Code = body.Code.Or(calendar.Code) ?? calendar.Code;
        calendar.Name = body.Name.Or(calendar.Name) ?? calendar.Name;
        calendar.Timezone = body.Timezone.Or(calendar.Timezone) ?? calendar.Timezone;
        calendar.CountryCode = body.CountryCode.Or(calendar.CountryCode)?.ToUpperInvariant() ?? calendar.CountryCode;
        calendar.RegionCode = body.RegionCode.Or(calendar.RegionCode)?.ToUpperInvariant();
        calendar.IsDefault = body.IsDefault.Or(calendar.IsDefault) ?? calendar.IsDefault;
        var id = calendar.Id;
        if (body.IsDefault.Value == true)
        {
            foreach (var other in await calendars.ListAsync(c => c.IsDefault && c.Id != id, cancellationToken).ConfigureAwait(false))
            {
                other.IsDefault = false;
                calendars.Update(other);
            }
        }

        if (body.Shifts.HasValue)
        {
            await store.RemoveShiftsAsync(id, cancellationToken).ConfigureAwait(false);
            foreach (var line in body.Shifts.Value ?? [])
            {
                await shifts.AddAsync(
                    new ManufacturingCalendarShift
                    {
                        CalendarId = id,
                        DayOfWeek = line.DayOfWeek.Value!.Value,
                        ShiftCode = line.ShiftCode.Value!,
                        StartTime = TimeOnly.ParseExact(line.StartTime.Value!, "HH:mm", CultureInfo.InvariantCulture),
                        EndTime = TimeOnly.ParseExact(line.EndTime.Value!, "HH:mm", CultureInfo.InvariantCulture),
                        BreakMinutes = line.BreakMinutes.Value ?? 0,
                        LaborMultiplier = line.LaborMultiplier.Value ?? 1m,
                    },
                    cancellationToken).ConfigureAwait(false);
            }
        }

        if (body.Closures.HasValue)
        {
            await store.RemoveClosuresAsync(id, cancellationToken).ConfigureAwait(false);
            foreach (var line in body.Closures.Value ?? [])
            {
                await closures.AddAsync(
                    new ManufacturingCalendarClosure
                    {
                        CalendarId = id,
                        StartsOn = line.StartsOn.Value!.Value,
                        EndsOn = line.EndsOn.Value!.Value,
                        Reason = line.Reason.Value,
                    },
                    cancellationToken).ConfigureAwait(false);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await store.DescribeAsync([calendar], cancellationToken).ConfigureAwait(false))[0];

    }
}
