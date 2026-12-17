// <copyright file="RescheduleMrpBlockCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.MrpPlanning.Common;
using FatturaFacile.Application.MrpPlanning.Engine;
using FatturaFacile.Domain.MrpPlanning;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MrpPlanning.Schedule;

/// <summary>Places the block again from the new day and marks it manual.</summary>
/// <param name="blocks">The blocks.</param>
/// <param name="proposals">The proposals.</param>
/// <param name="calendars">The calendars.</param>
/// <param name="store">The store.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class RescheduleMrpBlockCommandHandler(
    IRepository<MrpScheduleBlock> blocks,
    IRepository<MrpActionProposal> proposals,
    MrpCalendarReader calendars,
    MrpPlanStore store,
    IDateTimeProvider clock,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RescheduleMrpBlockCommand, MrpRescheduleDto>
{
    /// <inheritdoc/>
    public Task<MrpRescheduleDto> Handle(RescheduleMrpBlockCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MrpRescheduleDto> HandleCoreAsync(RescheduleMrpBlockCommand request, CancellationToken cancellationToken)
    {
        var block = await blocks.GetByIdAsync(request.BlockId, cancellationToken).ConfigureAwait(false) ?? throw MrpErrors.BlockNotFound();
        var runId = block.RunId;
        var rows = await proposals.ListAsync(p => p.RunId == runId, cancellationToken).ConfigureAwait(false);
        var proposal = rows.FirstOrDefault(p => p.Id == block.ProposalId) ?? throw MrpErrors.ProposalNotFound();
        if (proposal.Status is not (MrpVocabulary.Proposed or MrpVocabulary.Firm))
        {
            throw MrpErrors.BlockClosed();
        }

        var others = (await blocks.ListAsync(b => b.RunId == runId && b.Id != request.BlockId, cancellationToken).ConfigureAwait(false)).ToList();
        var origin = block.OriginalWorkCenterId ?? block.WorkCenterId;
        var target = request.WorkCenterId ?? block.WorkCenterId;
        var backward = request.StartDate is null && request.EndDate is not null;
        var anchor = (backward ? request.EndDate : request.StartDate) ?? block.StartDate;
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var ids = others.Select(b => b.WorkCenterId).Append(origin).Append(target);
        var (byCenter, alternatives) = await calendars.ReadAsync(ids, today, (anchor > today ? anchor : today).AddDays(800), cancellationToken).ConfigureAwait(false);
        if (target != origin && !(alternatives.TryGetValue(origin, out var allowed) && allowed.Contains(target)))
        {
            throw MrpErrors.NotAlternative();
        }

        var calendar = byCenter.GetValueOrDefault(target) ?? new WorkCenterCalendar(target, [], new Dictionary<DateOnly, int>());
        var segments = CapacityScheduler.Place(calendar, block.Minutes, anchor, backward, booked: null);
        block.WorkCenterId = target;
        block.OriginalWorkCenterId = target == origin ? null : origin;
        block.StartDate = segments[0].Date;
        block.EndDate = segments[^1].Date;
        block.Segments = [.. segments];
        block.IsManual = true;
        blocks.Update(block);
        others.Add(block);
        var (overloaded, maxLoad, count) = await store.RebuildAsync(runId, rows, others, byCenter, cancellationToken).ConfigureAwait(false);
        foreach (var row in rows)
        {
            proposals.Update(row);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new MrpRescheduleDto
        {
            Block = mapper.Map<MrpBlockDto>(block),
            Proposal = mapper.Map<MrpProposalDto>(proposal),
            Capacity = new MrpCapacityResultDto { OverloadedBuckets = overloaded, MaxLoadPercentage = maxLoad, Buckets = count },
        };
    }
}
