// <copyright file="CapturePflBaselineCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Handles <see cref="CapturePflBaselineCommand"/>.</summary>
/// <param name="book">The project reader.</param>
/// <param name="nodes">The WBS nodes.</param>
/// <param name="baselines">The baselines.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CapturePflBaselineCommandHandler(
    PflProjectBook book,
    IRepository<PflWbsNode> nodes,
    IRepository<PflBaseline> baselines,
    ICurrentUserService currentUser,
    TimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<CapturePflBaselineCommand, PflBaselineDto>
{
    /// <inheritdoc/>
    public Task<PflBaselineDto> Handle(CapturePflBaselineCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static PflSnapshot Snapshot(PflProject project, IReadOnlyList<PflWbsNode> found)
    {
        var frozen = new PflSnapshotProject(project.StartDate, project.TargetEndDate, project.PlannedHours, project.PlannedCost, project.PlannedRevenue);
        var ordered = found.OrderBy(n => n.SortOrder).ThenBy(n => n.WbsCode, StringComparer.Ordinal);
        return new PflSnapshot(frozen, [.. ordered.Select(Node)]);
    }

    private static PflSnapshotNode Node(PflWbsNode n) =>
        new(n.Id, n.WbsCode, n.Title, n.NodeType, n.StartDate, n.EndDate, n.DurationDays, n.PlannedHours, n.PlannedCost, n.PlannedRevenue);

    private async Task<PflBaselineDto> HandleCoreAsync(CapturePflBaselineCommand request, CancellationToken cancellationToken)
    {
        var project = await book.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var found = await nodes.ListAsync(n => n.ProjectId == project.Id, cancellationToken).ConfigureAwait(false);
        var existing = await baselines.ListAsync(b => b.ProjectId == project.Id, cancellationToken).ConfigureAwait(false);
        var baseline = new PflBaseline
        {
            ProjectId = project.Id,
            BaselineNumber = existing.Select(b => b.BaselineNumber).DefaultIfEmpty(0).Max() + 1,
            Name = request.Name.Value!,
            CapturedAt = clock.GetUtcNow().UtcDateTime,
            CapturedBy = currentUser.UserId,
            Snapshot = Snapshot(project, found).ToJson(),
        };
        baseline.AssignCompany(project.CompanyId);
        await baselines.AddAsync(baseline, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<PflBaselineDto>(baseline);
    }
}
