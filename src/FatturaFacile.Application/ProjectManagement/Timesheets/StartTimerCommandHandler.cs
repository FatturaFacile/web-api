// <copyright file="StartTimerCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Handles <see cref="StartTimerCommand"/>.</summary>
/// <param name="book">The shared rules.</param>
/// <param name="people">The person rules.</param>
/// <param name="sheets">The weekly sheets.</param>
/// <param name="timers">The running timers.</param>
/// <param name="nodes">The WBS nodes.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class StartTimerCommandHandler(TimerBook book, TimesheetAccess people, WeeklyTimesheets sheets, IRepository<PrjActiveTimer> timers, IRepository<PrjWbsNode> nodes, IUnitOfWork unitOfWork)
    : IRequestHandler<StartTimerCommand, TimerDto>
{
    /// <inheritdoc/>
    public Task<TimerDto> Handle(StartTimerCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TimerDto> HandleCoreAsync(StartTimerCommand request, CancellationToken cancellationToken)
    {
        var project = await sheets.ProjectForTimeAsync(request.ProjectId.Value!.Value, "project_id", cancellationToken).ConfigureAwait(false);
        var projectId = project.Id;
        if (request.WbsNodeId.Value is { } node && !await nodes.AnyAsync(n => n.Id == node && n.ProjectId == projectId, cancellationToken).ConfigureAwait(false))
        {
            throw TimesheetErrors.NodeNotInProject("wbs_node_id");
        }

        // The service desk has no tickets yet, so no ticket can be named.
        if (request.TicketId.Value is not null)
        {
            throw TimesheetErrors.UnknownTicket("ticket_id");
        }

        if (!PrjTimesheetVocabulary.ActivityTypes.Contains(request.ActivityTypeCode.Value!, StringComparer.Ordinal))
        {
            throw TimesheetErrors.UnknownActivity("activity_type_code");
        }

        var running = await book.CurrentAsync(cancellationToken).ConfigureAwait(false);
        var stopped = running is null ? null : await book.LogAsync(running, description: null, cancellationToken).ConfigureAwait(false);
        var timer = new PrjActiveTimer
        {
            EmployeeUserId = people.Me(),
            ProjectId = projectId,
            WbsNodeId = request.WbsNodeId.Value,
            ActivityTypeCode = request.ActivityTypeCode.Value!,
            IsBillable = request.IsBillable.Value!.Value,
            Description = request.Description.Value,
            StartedAt = book.Now,
        };
        timer.AssignCompany(project.CompanyId);
        await timers.AddAsync(timer, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var view = await book.DescribeAsync(timer, cancellationToken).ConfigureAwait(false);
        return view with { StoppedEntry = stopped };
    }
}
