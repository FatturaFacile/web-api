// <copyright file="ReverseAllocationRunCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>Handles <see cref="ReverseAllocationRunCommand"/>.</summary>
/// <param name="runs">The runs.</param>
/// <param name="entries">The postings.</param>
/// <param name="access">The permission of the runs.</param>
/// <param name="overheads">The overheads of the margin facts.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ReverseAllocationRunCommandHandler(
    IRepository<CostAllocationRun> runs,
    IRepository<ControllingLedgerEntry> entries,
    AllocationRunAccess access,
    MarginOverheadSynchronizer overheads,
    TimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<ReverseAllocationRunCommand, AllocationRunDto>
{
    /// <inheritdoc/>
    public Task<AllocationRunDto> Handle(ReverseAllocationRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<AllocationRunDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        await access.EnsureAllowedAsync(cancellationToken).ConfigureAwait(false);
        var run = await runs.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw ControllingErrors.AllocationRunNotFound();
        if (!string.Equals(run.Status, AllocationContract.Posted, StringComparison.Ordinal))
        {
            throw ControllingErrors.AllocationRunNotPosted();
        }

        var posted = await entries.ListAsync(e => e.AllocationRunId == id, cancellationToken).ConfigureAwait(false);
        foreach (var entry in posted)
        {
            await entries.AddAsync(AllocationJournal.Mirror(entry), cancellationToken).ConfigureAwait(false);
        }

        run.Status = AllocationContract.Reversed;
        run.ReversedAt = clock.GetUtcNow().UtcDateTime;
        runs.Update(run);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await overheads.SynchronizeAsync(run.FiscalYear, run.FiscalMonth, cancellationToken).ConfigureAwait(false);
        return mapper.Map<AllocationRunDto>(run);
    }
}
