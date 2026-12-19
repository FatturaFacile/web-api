// <copyright file="DeleteHolidayCalendarCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Handles <see cref="DeleteHolidayCalendarCommand"/>.</summary>
/// <param name="calendars">The calendars.</param>
/// <param name="actors">The actors.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteHolidayCalendarCommandHandler(IRepository<LmHolidayCalendar> calendars, LmActors actors, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteHolidayCalendarCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteHolidayCalendarCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteHolidayCalendarCommand request, CancellationToken cancellationToken)
    {
        await actors.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var calendar = await calendars.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw LmErrors.CalendarNotFound();
        calendars.Remove(calendar);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
