// <copyright file="DeleteWorkingCalendarCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.WorkingCalendars;

/// <summary>Deletes a calendar no work center uses.</summary>
/// <param name="calendars">The calendars.</param>
/// <param name="centers">The work centers.</param>
/// <param name="store">The calendar parts.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteWorkingCalendarCommandHandler(
    IRepository<ManufacturingWorkingCalendar> calendars,
    IRepository<ManufacturingWorkCenter> centers,
    WorkingCalendarStore store,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteWorkingCalendarCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteWorkingCalendarCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteWorkingCalendarCommand request, CancellationToken cancellationToken)
    {
        var calendar = await calendars.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.CalendarNotFound();
        var id = calendar.Id;
        if (await centers.AnyAsync(c => c.WorkingCalendarId == id, cancellationToken).ConfigureAwait(false))
        {
            throw MasterDataErrors.CalendarInUse();
        }

        await store.RemoveShiftsAsync(id, cancellationToken).ConfigureAwait(false);
        await store.RemoveClosuresAsync(id, cancellationToken).ConfigureAwait(false);
        calendars.Remove(calendar);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
