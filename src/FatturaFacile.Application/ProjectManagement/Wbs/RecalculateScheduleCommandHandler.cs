// <copyright file="RecalculateScheduleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>Handles <see cref="RecalculateScheduleCommand"/>.</summary>
/// <param name="book">The WBS book.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecalculateScheduleCommandHandler(
    WbsBook book,
    IUnitOfWork unitOfWork) : IRequestHandler<RecalculateScheduleCommand, WbsScheduleSummaryDto>
{
    /// <inheritdoc/>
    public Task<WbsScheduleSummaryDto> Handle(RecalculateScheduleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WbsScheduleSummaryDto> HandleCoreAsync(RecalculateScheduleCommand request, CancellationToken cancellationToken)
    {
        var tree = await book.OpenAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var shifted = book.Reschedule(tree, tree.Links);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var nodes = tree.Nodes.ToList();
        var finish = WbsOutline.Finish(nodes);
        var calendar = WorkingDays.For(tree.Project);
        var start = calendar.SnapForward(tree.Project.PlannedStartDate);
        return new WbsScheduleSummaryDto
        {
            ProjectFinish = finish,
            DurationDays = finish is { } end ? Math.Max(0, calendar.Offset(start, end.AddDays(1))) : 0,
            CriticalPath = WbsOutline.CriticalPath(nodes),
            ShiftedNodes = shifted,
            NodeCount = nodes.Count,
        };
    }
}
