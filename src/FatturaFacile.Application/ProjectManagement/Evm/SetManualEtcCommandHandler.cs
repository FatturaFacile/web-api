// <copyright file="SetManualEtcCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>Handles <see cref="SetManualEtcCommand"/>.</summary>
/// <param name="book">The projects.</param>
/// <param name="access">The management rights.</param>
/// <param name="tasks">The tasks.</param>
/// <param name="overrides">The manual estimates.</param>
/// <param name="snapshots">The snapshot computation.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SetManualEtcCommandHandler(
    ProjectBook book,
    PrjAccess access,
    IRepository<PrjTask> tasks,
    IRepository<PrjEtcOverride> overrides,
    FinancialSnapshots snapshots,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork) : IRequestHandler<SetManualEtcCommand, FinancialSnapshotDto>
{
    /// <inheritdoc/>
    public Task<FinancialSnapshotDto> Handle(SetManualEtcCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FinancialSnapshotDto> HandleCoreAsync(SetManualEtcCommand request, CancellationToken cancellationToken)
    {
        var project = await book.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        var node = request.WbsNodeId.Value;
        if (node is { } id && !await tasks.AnyAsync(t => t.Id == id && t.ProjectId == project.Id, cancellationToken).ConfigureAwait(false))
        {
            throw EvmErrors.NodeNotInProject();
        }

        var existing = await overrides.ListAsync(o => o.ProjectId == project.Id && o.WbsNodeId == node, cancellationToken).ConfigureAwait(false);
        if (request.EstimateToComplete.Value is not { } estimate)
        {
            foreach (var row in existing)
            {
                overrides.Remove(row);
            }
        }
        else
        {
            var saved = existing.Count > 0 ? existing[0] : new PrjEtcOverride { ProjectId = project.Id, WbsNodeId = node };
            saved.EstimateToComplete = FinancialEvm.Round(estimate);
            saved.Reason = request.Reason.Value;
            saved.SetBy = currentUser.UserId;
            if (existing.Count > 0)
            {
                overrides.Update(saved);
            }
            else
            {
                saved.AssignCompany(project.CompanyId);
                await overrides.AddAsync(saved, cancellationToken).ConfigureAwait(false);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var snapshot = await snapshots.ComputeAsync(project, "manual_etc", asOf: null, cancellationToken).ConfigureAwait(false);
        return FinancialSnapshotDto.From(snapshot);
    }
}
