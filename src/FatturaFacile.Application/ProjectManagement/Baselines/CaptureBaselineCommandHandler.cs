// <copyright file="CaptureBaselineCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Wbs;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Baselines;

/// <summary>Handles <see cref="CaptureBaselineCommand"/>.</summary>
/// <param name="book">The WBS book.</param>
/// <param name="baselines">The baselines.</param>
/// <param name="journal">The audit trail.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CaptureBaselineCommandHandler(
    WbsBook book,
    IRepository<PrjWbsBaseline> baselines,
    PrjJournal journal,
    ICurrentUserService currentUser,
    TimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<CaptureBaselineCommand, WbsBaselineDto>
{
    /// <inheritdoc/>
    public Task<WbsBaselineDto> Handle(CaptureBaselineCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WbsBaselineDto> HandleCoreAsync(CaptureBaselineCommand request, CancellationToken cancellationToken)
    {
        var tree = await book.OpenAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        if (tree.Nodes.Count == 0)
        {
            throw PrjErrors.BaselineNeedsNodes();
        }

        var existing = await baselines.ListAsync(b => b.ProjectId == tree.Project.Id, cancellationToken).ConfigureAwait(false);
        var number = existing.Count == 0 ? 1 : existing.Max(b => b.BaselineNumber) + 1;
        var nodes = BaselineSnapshots.TakeNodes([.. tree.Nodes]);
        var links = tree.Links.Select(d => new BaselineLink(d.PredecessorNodeId, d.SuccessorNodeId, d.DependencyType, d.LagDays)).ToList();
        var baseline = new PrjWbsBaseline
        {
            ProjectId = tree.Project.Id,
            BaselineNumber = number,
            Name = string.IsNullOrWhiteSpace(request.Name) ? string.Create(CultureInfo.InvariantCulture, $"Baseline {number}") : request.Name,
            CapturedAt = clock.GetUtcNow().UtcDateTime,
            CapturedBy = currentUser.UserId,
            Snapshot = BaselineSnapshots.Write(new BaselineSnapshot(BaselineSnapshots.TakeProject(tree.Project, nodes), nodes, links)),
        };
        baseline.AssignCompany(tree.Project.CompanyId);
        await baselines.AddAsync(baseline, cancellationToken).ConfigureAwait(false);
        var after = new Dictionary<string, object?>(StringComparer.Ordinal) { ["baseline_id"] = baseline.Id, ["nodes"] = nodes.Count };
        var description = string.Create(CultureInfo.InvariantCulture, $"WBS baseline {number} captured");
        await journal.RecordAsync(tree.Project, "wbs_baseline_captured", description, before: null, after, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return BaselineSnapshots.Describe(baseline);
    }
}
