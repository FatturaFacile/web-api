// <copyright file="CreateWorkflowHolidayCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Calendars;

/// <summary>Handles <see cref="CreateWorkflowHolidayCommand"/>.</summary>
/// <param name="calendars">The calendars.</param>
/// <param name="writer">The writer.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateWorkflowHolidayCommandHandler(
    IRepository<WorkflowBusinessCalendar> calendars,
    WorkflowHolidayWriter writer,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateWorkflowHolidayCommand, WorkflowHolidayDto>
{
    /// <inheritdoc/>
    public Task<WorkflowHolidayDto> Handle(CreateWorkflowHolidayCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkflowHolidayDto> HandleCoreAsync(CreateWorkflowHolidayCommand request, CancellationToken cancellationToken)
    {
        var calendar = await calendars.GetByIdAsync(request.CalendarId, cancellationToken).ConfigureAwait(false)
            ?? throw WorkflowErrors.CalendarNotFound();
        var day = new WorkflowPublicHoliday(
            request.HolidayDate.Value!.Value,
            request.Name.Value!.Trim(),
            request.HolidayType.Value ?? WorkflowHolidayTypes.Company,
            request.Region.Value);
        var written = await writer.UpsertAsync(calendar, [day], cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<WorkflowHolidayDto>(written[0]);
    }
}
