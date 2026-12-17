// <copyright file="PreviewCalendarDaysQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.WorkingCalendars;

/// <summary>Resolves the days of a window.</summary>
/// <param name="calendars">The calendars.</param>
/// <param name="store">The calendar parts.</param>
public sealed class PreviewCalendarDaysQueryHandler(IRepository<ManufacturingWorkingCalendar> calendars, WorkingCalendarStore store)
    : IRequestHandler<PreviewCalendarDaysQuery, IReadOnlyList<CalendarDayDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CalendarDayDto>> Handle(PreviewCalendarDaysQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CalendarDayDto>> HandleCoreAsync(PreviewCalendarDaysQuery request, CancellationToken cancellationToken)
    {
        var calendar = await calendars.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.CalendarNotFound();
        var resolver = await store.ResolverAsync(calendar, cancellationToken).ConfigureAwait(false);
        var first = DateOnly.Parse(request.From!, CultureInfo.InvariantCulture);
        var last = DateOnly.Parse(request.To!, CultureInfo.InvariantCulture);
        return [.. Enumerable.Range(0, last.DayNumber - first.DayNumber + 1).Select(i => resolver.Resolve(first.AddDays(i)))];
    }
}
