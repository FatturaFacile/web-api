// <copyright file="UpdateWorkingCalendarCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.WorkingCalendars;

/// <summary>Changes a working calendar.</summary>
/// <param name="calendars">The calendars.</param>
/// <param name="writer">The writer.</param>
public sealed class UpdateWorkingCalendarCommandHandler(IRepository<ManufacturingWorkingCalendar> calendars, WorkingCalendarWriter writer)
    : IRequestHandler<UpdateWorkingCalendarCommand, WorkingCalendarDto>
{
    /// <inheritdoc/>
    public Task<WorkingCalendarDto> Handle(UpdateWorkingCalendarCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkingCalendarDto> HandleCoreAsync(UpdateWorkingCalendarCommand request, CancellationToken cancellationToken)
    {
        var calendar = await calendars.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.CalendarNotFound();
        return await writer.SaveAsync(calendar, request, cancellationToken).ConfigureAwait(false);
    }
}
