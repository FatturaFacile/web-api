// <copyright file="GetWorkingCalendarQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.WorkingCalendars;

/// <summary>Reads a working calendar.</summary>
/// <param name="calendars">The calendars.</param>
/// <param name="store">The calendar parts.</param>
public sealed class GetWorkingCalendarQueryHandler(IRepository<ManufacturingWorkingCalendar> calendars, WorkingCalendarStore store)
    : IRequestHandler<GetWorkingCalendarQuery, WorkingCalendarDto>
{
    /// <inheritdoc/>
    public Task<WorkingCalendarDto> Handle(GetWorkingCalendarQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkingCalendarDto> HandleCoreAsync(GetWorkingCalendarQuery request, CancellationToken cancellationToken)
    {
        var calendar = await calendars.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.CalendarNotFound();
        return (await store.DescribeAsync([calendar], cancellationToken).ConfigureAwait(false))[0];
    }
}
