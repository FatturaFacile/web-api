// <copyright file="RecalculatePflCriticalPathCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Handles <see cref="RecalculatePflCriticalPathCommand"/>.</summary>
/// <param name="book">The project lookup.</param>
/// <param name="schedule">The plan of the project.</param>
public sealed class RecalculatePflCriticalPathCommandHandler(
    PflProjectBook book,
    PflSchedule schedule) : IRequestHandler<RecalculatePflCriticalPathCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(RecalculatePflCriticalPathCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(RecalculatePflCriticalPathCommand request, CancellationToken cancellationToken)
    {
        var project = await book.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        _ = await schedule.RefreshAsync(project, rollup: true, criticalPath: true, cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
