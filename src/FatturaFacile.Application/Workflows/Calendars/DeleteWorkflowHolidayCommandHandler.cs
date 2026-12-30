// <copyright file="DeleteWorkflowHolidayCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Calendars;

/// <summary>Handles <see cref="DeleteWorkflowHolidayCommand"/>.</summary>
/// <param name="holidays">The holidays.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteWorkflowHolidayCommandHandler(IRepository<WorkflowCalendarHoliday> holidays, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteWorkflowHolidayCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteWorkflowHolidayCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteWorkflowHolidayCommand request, CancellationToken cancellationToken)
    {
        var holiday = await holidays.GetByIdAsync(request.HolidayId, cancellationToken).ConfigureAwait(false);
        if (holiday is null || holiday.CalendarId != request.CalendarId)
        {
            throw WorkflowErrors.HolidayNotFound();
        }

        holidays.Remove(holiday);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
