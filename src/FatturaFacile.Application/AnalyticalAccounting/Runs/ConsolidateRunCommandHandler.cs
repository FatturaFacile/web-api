// <copyright file="ConsolidateRunCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>Handles <see cref="ConsolidateRunCommand"/> (Laravel "ApportionmentService::consolidate").</summary>
/// <param name="runs">The runs.</param>
/// <param name="schedules">The schedules.</param>
/// <param name="centers">The centers.</param>
/// <param name="entries">The entries of the analytical ledger.</param>
/// <param name="entryLines">The lines of the entries.</param>
/// <param name="calculator">The step-down calculator.</param>
/// <param name="writer">The snapshot writer.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ConsolidateRunCommandHandler(
    IRepository<ApportionmentRun> runs,
    IRepository<ApportionmentSchedule> schedules,
    IRepository<AnalyticalCenter> centers,
    IRepository<AnalyticalEntry> entries,
    IRepository<AnalyticalEntryLine> entryLines,
    RunCalculator calculator,
    RunSnapshotWriter writer,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<ConsolidateRunCommand, RunDto>
{
    /// <inheritdoc/>
    public Task<RunDto> Handle(ConsolidateRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RunDto> HandleCoreAsync(ConsolidateRunCommand request, CancellationToken cancellationToken)
    {
        var draft = await runs.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AnalyticalErrors.RunNotFound();
        if (!string.Equals(draft.Status, ApportionmentRunStatuses.Preview, StringComparison.Ordinal))
        {
            throw AnalyticalErrors.RunNotPreview();
        }

        var scheduleId = draft.ApportionmentScheduleId;
        if (await runs.AnyAsync(r => r.PeriodKey == draft.PeriodKey && r.Status == ApportionmentRunStatuses.Consolidated && r.ApportionmentScheduleId == scheduleId, cancellationToken).ConfigureAwait(false))
        {
            throw AnalyticalErrors.RunAlreadyConsolidated(draft.PeriodKey);
        }

        var schedule = await schedules.GetByIdAsync(scheduleId ?? Guid.Empty, cancellationToken).ConfigureAwait(false) ?? throw AnalyticalErrors.ScheduleNotFound();
        var result = await calculator.ComputeAsync(schedule.Id, draft.PeriodKey, cancellationToken).ConfigureAwait(false);
        if (result.Allocations.Count == 0)
        {
            throw AnalyticalErrors.RunNothingToApportion();
        }

        var snapshot = await writer.StoreAsync(schedule.Id, draft.PeriodKey, ApportionmentRunStatuses.Consolidated, result, draft, cancellationToken).ConfigureAwait(false);
        var known = (await centers.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        foreach (var posted in RunPoster.Build(snapshot.Run, snapshot.Allocations, known))
        {
            await entries.AddAsync(posted.Entry, cancellationToken).ConfigureAwait(false);
            foreach (var line in posted.Lines)
            {
                await entryLines.AddAsync(line, cancellationToken).ConfigureAwait(false);
            }
        }

        snapshot.Run.ConsolidatedAt = clock.UtcNow;
        snapshot.Run.ConsolidatedBy = currentUser.UserId;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return RunDtoFactory.Create(mapper, snapshot);
    }
}
