// <copyright file="ReverseRunCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Application.AnalyticalAccounting.Entries;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>Handles <see cref="ReverseRunCommand"/> (Laravel "ApportionmentService::reverse").</summary>
/// <param name="runs">The runs.</param>
/// <param name="entries">The entries of the analytical ledger.</param>
/// <param name="entryLines">The lines of the entries.</param>
/// <param name="trace">The trace loader.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ReverseRunCommandHandler(
    IRepository<ApportionmentRun> runs,
    IRepository<AnalyticalEntry> entries,
    IRepository<AnalyticalEntryLine> entryLines,
    RunTrace trace,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<ReverseRunCommand, RunDto>
{
    /// <inheritdoc/>
    public Task<RunDto> Handle(ReverseRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RunDto> HandleCoreAsync(ReverseRunCommand request, CancellationToken cancellationToken)
    {
        var run = await runs.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AnalyticalErrors.RunNotFound();
        if (!string.Equals(run.Status, ApportionmentRunStatuses.Consolidated, StringComparison.Ordinal))
        {
            throw AnalyticalErrors.RunNotConsolidated();
        }

        var posted = await entries.ListAsync(
            e => e.ApportionmentRunId == run.Id && e.EntryType == AnalyticalEntryTypes.StepDownApportionment && !e.IsReversed,
            cancellationToken).ConfigureAwait(false);
        foreach (var entry in posted)
        {
            var original = await entryLines.ListAsync(l => l.AnalyticalEntryId == entry.Id, cancellationToken).ConfigureAwait(false);
            var (reversal, mirrored) = EntryMirror.Reverse(entry, original, request.Reason.Value);
            await entries.AddAsync(reversal, cancellationToken).ConfigureAwait(false);
            foreach (var line in mirrored)
            {
                await entryLines.AddAsync(line, cancellationToken).ConfigureAwait(false);
            }

            entries.Update(entry);
        }

        run.Status = ApportionmentRunStatuses.Reversed;
        run.ReversedAt = clock.UtcNow;
        run.ReversedBy = currentUser.UserId;
        run.ReversalReason = request.Reason.Value;
        runs.Update(run);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return RunDtoFactory.Create(mapper, await trace.LoadAsync(run, cancellationToken).ConfigureAwait(false));
    }
}
