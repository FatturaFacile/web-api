// <copyright file="ExecuteMrpRunCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.MrpPlanning.Common;
using FatturaFacile.Application.MrpPlanning.Engine;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.MrpPlanning;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MrpPlanning.Runs;

/// <summary>Loads the data, calculates the plan and saves it in one unit of work.</summary>
/// <param name="runs">The runs.</param>
/// <param name="proposals">The proposals.</param>
/// <param name="blocks">The blocks.</param>
/// <param name="items">The items.</param>
/// <param name="tenantRows">The tenantRows.</param>
/// <param name="loader">The loader.</param>
/// <param name="store">The store.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class ExecuteMrpRunCommandHandler(
    IRepository<MrpRunExecution> runs,
    IRepository<MrpActionProposal> proposals,
    IRepository<MrpScheduleBlock> blocks,
    IRepository<ManufacturingItem> items,
    IRepository<Tenant> tenantRows,
    MrpSnapshotLoader loader,
    MrpPlanStore store,
    ITenantProvider tenants,
    IDateTimeProvider clock,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ExecuteMrpRunCommand, MrpRunDto>
{
    /// <inheritdoc/>
    public Task<MrpRunDto> Handle(ExecuteMrpRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Dictionary<string, string> Signatures(MrpSnapshot snapshot)
    {
        var demands = snapshot.Demands.ToLookup(d => d.ItemId);
        var supplies = snapshot.Supplies.ToLookup(s => s.ItemId);
        return snapshot.Items.ToDictionary(
            p => p.Key.ToString(),
            p => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new
            {
                Item = p.Value,
                Demands = demands[p.Key].OrderBy(d => d.SourceId, StringComparer.Ordinal).ThenBy(d => d.Date),
                Supplies = supplies[p.Key].OrderBy(s => s.Reference, StringComparer.Ordinal).ThenBy(s => s.Date),
            })))),
            StringComparer.Ordinal);
    }

    private static HashSet<Guid> Unchanged(MrpSnapshot snapshot, Dictionary<string, string> signatures, IDictionary<string, string> before)
    {
        var changed = new Queue<Guid>(snapshot.Items.Keys.Where(id => !before.TryGetValue(id.ToString(), out var old) || !string.Equals(old, signatures[id.ToString()], StringComparison.Ordinal)));
        var dirty = changed.ToHashSet();

        // A changed parent changes the dependent demand of everything below it.
        while (changed.TryDequeue(out var id))
        {
            foreach (var child in snapshot.Items[id].Components.Select(c => c.ChildItemId).Where(snapshot.Items.ContainsKey))
            {
                if (dirty.Add(child))
                {
                    changed.Enqueue(child);
                }
            }
        }

        return [.. snapshot.Items.Keys.Where(id => !dirty.Contains(id))];
    }

    private static MrpActionProposal ToRow(Guid runId, PlannedProposal proposal, Guid? productId)
    {
        var row = new MrpActionProposal
        {
            RunId = runId,
            ItemId = proposal.ItemId,
            ProductId = productId,
            BomId = proposal.BomId,
            WorkCenterId = proposal.WorkCenterId,
            LowLevelCode = proposal.LowLevelCode,
            ProposalType = proposal.Type,
            GrossRequirementQty = proposal.GrossQty,
            ProjectedOnHandQty = proposal.ProjectedOnHandQty,
            NetRequirementQty = proposal.NetQty,
            RequiredQty = proposal.RequiredQty,
            SuggestedOrderQty = proposal.SuggestedQty,
            NeedByDate = proposal.NeedBy,
            ReleaseOrderByDate = proposal.ReleaseBy,
            PlannedStartAt = proposal.PlannedStart.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc),
            PlannedEndAt = proposal.PlannedEnd.ToDateTime(new TimeOnly(23, 59, 59), DateTimeKind.Utc),
            Pegging = proposal.Pegging,
            SupplyReference = proposal.SupplyReference,
        };
        row.SetExceptionCodes(proposal.Exceptions);
        return row;
    }

    private async Task<(HashSet<Guid> Items, List<MrpActionProposal> Proposals)> KeptAsync(MrpSnapshot snapshot, Dictionary<string, string> signatures, CancellationToken cancellationToken)
    {
        var completed = await runs.ListAsync(r => r.Status == MrpVocabulary.Completed, cancellationToken).ConfigureAwait(false);
        var previous = completed.OrderByDescending(r => r.CompletedAt).FirstOrDefault();
        if (previous is null || previous.ItemSignatures.Count == 0)
        {
            return ([], []);
        }

        var unchanged = Unchanged(snapshot, signatures, previous.ItemSignatures);
        var runId = previous.Id;
        var rows = await proposals.ListAsync(p => p.RunId == runId && p.Status == MrpVocabulary.Proposed, cancellationToken).ConfigureAwait(false);
        return (unchanged, [.. rows.Where(p => unchanged.Contains(p.ItemId))]);
    }

    private async Task PlanAsync(MrpRunExecution run, RunParameters settings, CancellationToken cancellationToken)
    {
        var snapshot = await loader.LoadAsync(settings, cancellationToken).ConfigureAwait(false);
        var signatures = Signatures(snapshot);
        var (keptItems, kept) = string.Equals(run.RunMode, MrpVocabulary.NetChange, StringComparison.Ordinal)
            ? await KeptAsync(snapshot, signatures, cancellationToken).ConfigureAwait(false)
            : ([], []);

        // Firm proposals are already fixed blocks of the snapshot; the kept ones of a net change run join them.
        var carried = (await proposals.ListAsync(p => p.Status == MrpVocabulary.Firm, cancellationToken).ConfigureAwait(false)).ToList();
        var firmCount = carried.Count;
        carried.AddRange(kept);
        var carriedIds = carried.ConvertAll(p => p.Id);
        var carriedBlocks = (await blocks.ListAsync(b => carriedIds.Contains(b.ProposalId), cancellationToken).ConfigureAwait(false)).ToList();
        var keptIds = kept.Select(p => p.Id).ToHashSet();
        snapshot = snapshot with { FixedBlocks = [.. snapshot.FixedBlocks, .. carriedBlocks.Where(b => keptIds.Contains(b.ProposalId)).Select(MrpPlanStore.ToPlan)] };
        var result = MrpCalculator.Calculate(snapshot);

        var itemIds = snapshot.Items.Keys.ToList();
        var products = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id, i => i.ProductId);
        var rows = result.Proposals.Where(p => !keptItems.Contains(p.ItemId)).ToDictionary(p => p.Id, p => ToRow(run.Id, p, products.GetValueOrDefault(p.ItemId)));

        // Pegging refers to the temporary identifiers of the engine.
        var finalIds = rows.ToDictionary(p => p.Key.ToString(), p => p.Value.Id.ToString(), StringComparer.Ordinal);
        foreach (var row in rows.Values)
        {
            row.Pegging = [.. row.Pegging.Select(peg => finalIds.TryGetValue(peg.Id, out var id) ? peg with { Id = id } : peg)];
        }

        var newBlocks = result.Blocks.Where(b => rows.ContainsKey(b.ProposalId)).Select(b => MrpPlanStore.ToBlock(run.Id, rows[b.ProposalId].Id, b)).ToList();
        foreach (var proposal in carried)
        {
            proposal.RunId = run.Id;
        }

        foreach (var block in carriedBlocks)
        {
            block.RunId = run.Id;
        }

        List<MrpActionProposal> all = [.. rows.Values, .. carried];
        var (overloaded, maxLoad, _) = await store.RebuildAsync(run.Id, all, [.. newBlocks, .. carriedBlocks], snapshot.Calendars, cancellationToken).ConfigureAwait(false);
        foreach (var proposal in carried)
        {
            proposals.Update(proposal);
        }

        foreach (var block in carriedBlocks)
        {
            blocks.Update(block);
        }

        foreach (var row in rows.Values)
        {
            await proposals.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }

        foreach (var block in newBlocks)
        {
            await blocks.AddAsync(block, cancellationToken).ConfigureAwait(false);
        }

        run.ItemSignatures = signatures;
        run.SummaryMetrics = new MrpRunMetrics
        {
            ItemsPlanned = snapshot.Items.Count,
            MaxLowLevelCode = result.MaxLowLevelCode,
            ProposalsTotal = all.Count,
            ProposalsByType = all.GroupBy(p => p.ProposalType, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal),
            ExceptionsByCode = all.SelectMany(p => p.ExceptionCodes()).GroupBy(c => c, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal),
            OverloadedBuckets = overloaded,
            MaxLoadPercentage = maxLoad,
            KeptProposals = kept.Count,
            FirmCarriedOver = firmCount,
        };
    }

    private async Task<MrpRunDto> HandleCoreAsync(ExecuteMrpRunCommand request, CancellationToken cancellationToken)
    {
        var started = Stopwatch.GetTimestamp();
        var now = clock.UtcNow;
        var run = new MrpRunExecution
        {
            RunCode = $"MRP-{now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture)}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}",
            RunMode = request.RunMode ?? MrpVocabulary.Regenerative,
            PlanningHorizonDays = request.PlanningHorizonDays!.Value,
            CapacitySchedulingMode = request.CapacitySchedulingMode ?? MrpVocabulary.Infinite,
            SchedulingDirection = request.SchedulingDirection ?? MrpVocabulary.Backward,
            IncludeCrossBorderCustomsLeadTime = request.IncludeCrossBorderCustomsLeadTime,
            ApplySupplierShutdownCalendars = request.ApplySupplierShutdownCalendars,
            StartedAt = now,
        };
        var tenant = await tenantRows.GetByIdAsync(tenants.TenantId!.Value, cancellationToken).ConfigureAwait(false);
        var settings = new RunParameters(
            DateOnly.FromDateTime(now),
            run.PlanningHorizonDays,
            string.Equals(run.CapacitySchedulingMode, MrpVocabulary.Finite, StringComparison.Ordinal),
            string.Equals(run.SchedulingDirection, MrpVocabulary.Backward, StringComparison.Ordinal),
            run.IncludeCrossBorderCustomsLeadTime,
            run.ApplySupplierShutdownCalendars,
            tenant?.Country ?? "CH");
        try
        {
            await PlanAsync(run, settings, cancellationToken).ConfigureAwait(false);
            run.Status = MrpVocabulary.Completed;
        }
        catch (BomCycleException exception)
        {
            run.Status = MrpVocabulary.Failed;
            run.ErrorMessage = exception.Message.Length > 1000 ? exception.Message[..1000] : exception.Message;
        }

        run.CompletedAt = clock.UtcNow;
        run.ExecutionDurationMs = (int)Stopwatch.GetElapsedTime(started).TotalMilliseconds;
        await runs.AddAsync(run, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<MrpRunDto>(run);
    }
}
