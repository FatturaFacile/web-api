// <copyright file="FiscalCalendarDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// A fiscal calendar.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="LedgerType">The ledger.</param>
/// <param name="CalendarType">The shape.</param>
/// <param name="StartMonth">The month in which a year starts.</param>
/// <param name="WeekEndDay">The weekday that ends a week-based period (0 is Sunday).</param>
/// <param name="EndsOnLastWeekdayOfMonth">Whether a week-based year ends on the last such weekday of its month.</param>
/// <param name="HasSpecialPeriod">Whether a year has an adjustment period.</param>
/// <param name="IsTemplate">Whether it is a shared template.</param>
public sealed record FiscalCalendarDto(
    Guid Id,
    string Code,
    string Name,
    string LedgerType,
    string CalendarType,
    int StartMonth,
    int WeekEndDay,
    bool EndsOnLastWeekdayOfMonth,
    bool HasSpecialPeriod,
    bool IsTemplate)
{
    /// <summary>
    /// Builds the DTO of a calendar.
    /// </summary>
    /// <param name="calendar">The calendar.</param>
    /// <returns>The DTO.</returns>
    public static FiscalCalendarDto From(Domain.Ledger.FiscalCalendar calendar)
    {
        ArgumentNullException.ThrowIfNull(calendar);
        return new FiscalCalendarDto(
            calendar.Id,
            calendar.Code,
            calendar.Name,
            calendar.LedgerType,
            calendar.CalendarType,
            calendar.StartMonth,
            (int)calendar.WeekEndDay,
            calendar.EndsOnLastWeekdayOfMonth,
            calendar.HasSpecialPeriod,
            calendar.TenantId is null);
    }
}
