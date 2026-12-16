// <copyright file="ExecuteAllocationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>Handles <see cref="ExecuteAllocationCommand"/>: one posted run per month.</summary>
/// <param name="runs">The runs.</param>
/// <param name="entries">The postings.</param>
/// <param name="planner">The planner.</param>
/// <param name="access">The permission of the runs.</param>
/// <param name="overheads">The overheads of the margin facts.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ExecuteAllocationCommandHandler(
    IRepository<CostAllocationRun> runs,
    IRepository<ControllingLedgerEntry> entries,
    AllocationPlanner planner,
    AllocationRunAccess access,
    MarginOverheadSynchronizer overheads,
    ICurrentUserService currentUser,
    TimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<ExecuteAllocationCommand, AllocationRunDto>
{
    /// <inheritdoc/>
    public Task<AllocationRunDto> Handle(ExecuteAllocationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.FiscalYear.Value!.Value, request.FiscalMonth.Value!.Value, cancellationToken);
    }

    private async Task<AllocationRunDto> HandleCoreAsync(int year, int month, CancellationToken cancellationToken)
    {
        await access.EnsureAllowedAsync(cancellationToken).ConfigureAwait(false);
        if (await runs.AnyAsync(r => r.FiscalYear == year && r.FiscalMonth == month && r.Status == AllocationContract.Posted, cancellationToken).ConfigureAwait(false))
        {
            throw ControllingErrors.AllocationAlreadyPosted();
        }

        var preview = await planner.PlanAsync(year, month, cancellationToken).ConfigureAwait(false);
        if (preview.Transfers.Count == 0)
        {
            throw ControllingErrors.AllocationNothingToAllocate();
        }

        var run = new CostAllocationRun
        {
            FiscalYear = year,
            FiscalMonth = month,
            Status = AllocationContract.Posted,
            TotalAllocatedAmount = preview.TotalAllocated,
            ExecutedBy = currentUser.UserId,
            ExecutedAt = clock.GetUtcNow().UtcDateTime,
        };
        run.EnsureIdentity();
        await runs.AddAsync(run, cancellationToken).ConfigureAwait(false);
        foreach (var entry in AllocationJournal.Post(run, preview.Transfers))
        {
            await entries.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await overheads.SynchronizeAsync(year, month, cancellationToken).ConfigureAwait(false);
        return mapper.Map<AllocationRunDto>(run);
    }
}
