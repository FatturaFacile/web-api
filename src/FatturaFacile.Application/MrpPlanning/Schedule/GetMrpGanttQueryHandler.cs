// <copyright file="GetMrpGanttQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.MrpPlanning.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.MrpPlanning;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MrpPlanning.Schedule;

/// <summary>Reads the blocks and buckets of a window per work center.</summary>
/// <param name="runs">The runs.</param>
/// <param name="proposals">The proposals.</param>
/// <param name="blocks">The blocks.</param>
/// <param name="buckets">The buckets.</param>
/// <param name="items">The items.</param>
/// <param name="centers">The centers.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetMrpGanttQueryHandler(
    IRepository<MrpRunExecution> runs,
    IRepository<MrpActionProposal> proposals,
    IRepository<MrpScheduleBlock> blocks,
    IRepository<MrpCapacityBucket> buckets,
    IRepository<ManufacturingItem> items,
    IRepository<ManufacturingWorkCenter> centers,
    IMapper mapper)
    : IRequestHandler<GetMrpGanttQuery, MrpGanttDto>
{
    /// <inheritdoc/>
    public Task<MrpGanttDto> Handle(GetMrpGanttQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private MrpGanttBlockDto Describe(MrpScheduleBlock block, Dictionary<Guid, MrpActionProposal> byProposal, Dictionary<Guid, ManufacturingItem> byItem)
    {
        var proposal = byProposal.GetValueOrDefault(block.ProposalId);
        var item = proposal is null ? null : byItem.GetValueOrDefault(proposal.ItemId);
        return mapper.Map<MrpGanttBlockDto>(block) with
        {
            ItemCode = item?.ItemCode,
            ItemName = item?.Name,
            ProposalStatus = proposal?.Status,
            ExceptionMessages = proposal?.ExceptionCodes() ?? [],
        };
    }

    private async Task<MrpGanttDto> HandleCoreAsync(GetMrpGanttQuery request, CancellationToken cancellationToken)
    {
        _ = await runs.GetByIdAsync(request.RunId, cancellationToken).ConfigureAwait(false) ?? throw MrpErrors.RunNotFound();
        var from = DateOnly.ParseExact(request.From!, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var to = DateOnly.ParseExact(request.To!, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var wanted = request.WorkCenterIds.Select(Guid.Parse).Distinct().ToList();
        var runId = request.RunId;
        var shown = (await blocks.ListAsync(b => b.RunId == runId && b.StartDate <= to && b.EndDate >= from, cancellationToken).ConfigureAwait(false))
            .Where(b => wanted.Count == 0 || wanted.Contains(b.WorkCenterId))
            .OrderBy(b => b.StartDate).ThenBy(b => b.OperationSequence).ToList();
        var days = (await buckets.ListAsync(b => b.RunId == runId && b.BucketDate >= from && b.BucketDate <= to, cancellationToken).ConfigureAwait(false))
            .Where(b => wanted.Count == 0 || wanted.Contains(b.WorkCenterId))
            .OrderBy(b => b.BucketDate).ToList();
        var proposalIds = shown.Select(b => b.ProposalId).Distinct().ToList();
        var byProposal = (await proposals.ListAsync(p => proposalIds.Contains(p.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);
        var itemIds = byProposal.Values.Select(p => p.ItemId).Distinct().ToList();
        var byItem = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var centerIds = wanted.Concat(shown.Select(b => b.WorkCenterId)).Concat(days.Select(b => b.WorkCenterId)).Distinct().ToList();
        var names = (await centers.ListAsync(c => centerIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var rows = new List<MrpGanttWorkCenterDto>();
        foreach (var id in centerIds)
        {
            var center = names.GetValueOrDefault(id);
            var loads = days.Where(b => b.WorkCenterId == id).Select(mapper.Map<MrpGanttBucketDto>);
            var placed = shown.Where(b => b.WorkCenterId == id).Select(b => Describe(b, byProposal, byItem));
            rows.Add(new MrpGanttWorkCenterDto
            {
                Id = id,
                Code = center?.WorkCenterCode,
                Name = center?.Name,
                AlternativeWorkCenterIds = [.. center?.AlternateWorkCenterIds ?? []],
                Buckets = [.. loads],
                Blocks = [.. placed],
            });
        }

        return new MrpGanttDto { RunId = runId, From = from, To = to, WorkCenters = rows };
    }
}
