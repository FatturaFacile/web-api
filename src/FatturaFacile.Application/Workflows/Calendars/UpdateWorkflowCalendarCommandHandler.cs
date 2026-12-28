// <copyright file="UpdateWorkflowCalendarCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Calendars;

/// <summary>Handles <see cref="UpdateWorkflowCalendarCommand"/>.</summary>
/// <param name="calendars">The calendars.</param>
/// <param name="holidays">The holidays.</param>
/// <param name="writer">The writer.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateWorkflowCalendarCommandHandler(
    IRepository<WorkflowBusinessCalendar> calendars,
    IRepository<WorkflowCalendarHoliday> holidays,
    WorkflowCalendarWriter writer,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateWorkflowCalendarCommand, WorkflowCalendarDto>
{
    /// <inheritdoc/>
    public Task<WorkflowCalendarDto> Handle(UpdateWorkflowCalendarCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkflowCalendarDto> HandleCoreAsync(UpdateWorkflowCalendarCommand request, CancellationToken cancellationToken)
    {
        var calendar = await calendars.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw WorkflowErrors.CalendarNotFound();
        await writer.ApplyAsync(calendar, request.Fields, cancellationToken).ConfigureAwait(false);
        calendars.Update(calendar);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var id = calendar.Id;
        var count = await holidays.CountAsync(h => h.CalendarId == id, cancellationToken).ConfigureAwait(false);
        return mapper.Map<WorkflowCalendarDto>(calendar) with { HolidaysCount = count };
    }
}
