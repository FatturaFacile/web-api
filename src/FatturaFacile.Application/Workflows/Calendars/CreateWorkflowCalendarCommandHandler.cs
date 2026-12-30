// <copyright file="CreateWorkflowCalendarCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Calendars;

/// <summary>Handles <see cref="CreateWorkflowCalendarCommand"/>.</summary>
/// <param name="calendars">The calendars.</param>
/// <param name="writer">The writer.</param>
/// <param name="tenant">The current tenant.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateWorkflowCalendarCommandHandler(
    IRepository<WorkflowBusinessCalendar> calendars,
    WorkflowCalendarWriter writer,
    ITenantProvider tenant,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateWorkflowCalendarCommand, WorkflowCalendarDto>
{
    /// <inheritdoc/>
    public Task<WorkflowCalendarDto> Handle(CreateWorkflowCalendarCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkflowCalendarDto> HandleCoreAsync(CreateWorkflowCalendarCommand request, CancellationToken cancellationToken)
    {
        var calendar = new WorkflowBusinessCalendar();
        calendar.AssignTenant(tenant.TenantId);
        await writer.ApplyAsync(calendar, request.Fields, cancellationToken).ConfigureAwait(false);
        await calendars.AddAsync(calendar, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<WorkflowCalendarDto>(calendar);
    }
}
