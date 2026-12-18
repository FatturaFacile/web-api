// <copyright file="AllocateOverheadCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>Handles <see cref="AllocateOverheadCommand"/>: allocates the pool, then recomputes the snapshot of every project that received a share.</summary>
/// <param name="access">The management rights.</param>
/// <param name="allocator">The allocation.</param>
/// <param name="book">The projects.</param>
/// <param name="snapshots">The snapshot computation.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AllocateOverheadCommandHandler(PrjAccess access, OverheadAllocator allocator, ProjectBook book, FinancialSnapshots snapshots, IUnitOfWork unitOfWork)
    : IRequestHandler<AllocateOverheadCommand, OverheadAllocationDto>
{
    /// <inheritdoc/>
    public Task<OverheadAllocationDto> Handle(AllocateOverheadCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OverheadAllocationDto> HandleCoreAsync(AllocateOverheadCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var ids = (request.ProjectIds.Value ?? []).Select(Guid.Parse).ToList();
        var run = new OverheadRun(
            request.RunKey.Value!,
            request.CostCenterId.Value!.Value,
            request.PoolAmount.Value!.Value,
            request.PeriodStart.Value!.Value,
            request.PeriodEnd.Value!.Value,
            request.Driver.Value!,
            request.Weights.Value ?? new Dictionary<string, decimal>(StringComparer.Ordinal),
            ids);
        var result = await allocator.AllocateAsync(run, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        foreach (var share in result.Allocations)
        {
            var project = await book.RequireAsync(share.ProjectId, cancellationToken).ConfigureAwait(false);
            _ = await snapshots.ComputeAsync(project, "overhead_allocation", asOf: null, cancellationToken).ConfigureAwait(false);
        }

        return result;
    }
}
