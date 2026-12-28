// <copyright file="SeedWorkflowHolidaysCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Calendars;

/// <summary>Handles <see cref="SeedWorkflowHolidaysCommand"/>.</summary>
/// <param name="calendars">The calendars.</param>
/// <param name="writer">The writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SeedWorkflowHolidaysCommandHandler(
    IRepository<WorkflowBusinessCalendar> calendars,
    WorkflowHolidayWriter writer,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SeedWorkflowHolidaysCommand, WorkflowHolidaysWrittenDto>
{
    /// <inheritdoc/>
    public Task<WorkflowHolidaysWrittenDto> Handle(SeedWorkflowHolidaysCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkflowHolidaysWrittenDto> HandleCoreAsync(SeedWorkflowHolidaysCommand request, CancellationToken cancellationToken)
    {
        var calendar = await calendars.GetByIdAsync(request.CalendarId, cancellationToken).ConfigureAwait(false)
            ?? throw WorkflowErrors.CalendarNotFound();
        var days = WorkflowHolidayCalendar.For(request.Country.Value!, request.Year.Value!.Value, request.Canton.Value, request.PatronSaint.Value);
        var written = await writer.UpsertAsync(calendar, days, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new WorkflowHolidaysWrittenDto(written.Count);
    }
}
