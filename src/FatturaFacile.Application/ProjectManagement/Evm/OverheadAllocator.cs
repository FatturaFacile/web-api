// <copyright file="OverheadAllocator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>
/// Allocates an overhead pool of a cost centre (general costs) to projects by a driver: approved hours of the period, direct
/// cost of the period, or custom weights. Each project receives one ledger line of source overhead allocation (the pool is
/// in the company currency); the shares are rounded to four decimals and the last project takes the rounding difference, so
/// the allocated amounts always add up to the pool. A run is identified by its key: running it again replaces its lines, and
/// projects that dropped out of the run lose theirs.
/// </summary>
/// <param name="projects">The projects.</param>
/// <param name="hours">The time entries.</param>
/// <param name="costs">The cost entries.</param>
/// <param name="ledger">The ledger lines.</param>
/// <param name="rates">The currency conversion.</param>
public sealed class OverheadAllocator(
    IRepository<PrjProject> projects,
    IRepository<PrjTimeEntry> hours,
    IRepository<PrjCostEntry> costs,
    IRepository<PrjCostLedgerEntry> ledger,
    LedgerRates rates)
{
    /// <summary>Allocates the pool.</summary>
    /// <param name="run">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The allocation; the ledger lines are tracked, not saved.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">No project carries a driver value.</exception>
    public Task<OverheadAllocationDto> AllocateAsync(OverheadRun run, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        return AllocateCoreAsync(run, cancellationToken);
    }

    private static Dictionary<Guid, decimal> Split(decimal pool, Dictionary<Guid, decimal> weights, decimal total)
    {
        var amounts = new Dictionary<Guid, decimal>();
        var keys = weights.Where(w => w.Value > 0m).Select(w => w.Key).ToList();
        var remaining = pool;
        foreach (var id in keys)
        {
            var amount = id == keys[^1] ? FinancialEvm.Round(remaining) : FinancialEvm.Round(pool * (weights[id] / total));
            remaining = FinancialEvm.Round(remaining - amount);
            amounts[id] = amount;
        }

        return amounts;
    }

    private async Task<OverheadAllocationDto> AllocateCoreAsync(OverheadRun run, CancellationToken cancellationToken)
    {
        var chosen = run.ProjectIds.ToHashSet();
        var found = chosen.Count > 0
            ? await projects.ListAsync(p => chosen.Contains(p.Id), cancellationToken).ConfigureAwait(false)
            : await projects.ListAsync(p => p.Status != PrjVocabulary.Closed && p.Status != PrjVocabulary.Cancelled && p.Status != PrjVocabulary.Draft, cancellationToken).ConfigureAwait(false);
        var candidates = found.OrderBy(p => p.ProjectNumber, StringComparer.Ordinal).ToList();
        var weights = await WeightsAsync(run, candidates, cancellationToken).ConfigureAwait(false);
        var total = weights.Values.Sum();
        if (total <= 0m)
        {
            throw EvmErrors.NoDriverValue();
        }

        var pool = FinancialEvm.Round(run.Pool);
        var amounts = Split(pool, weights, total);
        await PersistAsync(run, candidates, amounts, cancellationToken).ConfigureAwait(false);
        var shares = amounts.Select(a => new OverheadShareDto { ProjectId = a.Key, SharePercent = FinancialEvm.Percent(a.Value / pool), Amount = a.Value }).ToList();
        return new OverheadAllocationDto { RunKey = run.RunKey, Driver = run.Driver, PoolAmount = pool, AllocatedAmount = FinancialEvm.Round(amounts.Values.Sum()), Allocations = shares };
    }

    private async Task<Dictionary<Guid, decimal>> WeightsAsync(OverheadRun run, IReadOnlyList<PrjProject> candidates, CancellationToken cancellationToken)
    {
        var weights = candidates.ToDictionary(p => p.Id, _ => 0m);
        var ids = weights.Keys.ToList();
        if (string.Equals(run.Driver, PrjLedgerVocabulary.DriverCustomWeights, StringComparison.Ordinal))
        {
            foreach (var (key, weight) in run.CustomWeights)
            {
                if (Guid.TryParse(key, out var id) && weights.ContainsKey(id))
                {
                    weights[id] = weight;
                }
            }

            return weights;
        }

        if (string.Equals(run.Driver, PrjLedgerVocabulary.DriverLaborHours, StringComparison.Ordinal))
        {
            var entries = await hours.ListAsync(h => ids.Contains(h.ProjectId) && h.Status == PrjTimesheetVocabulary.EntryApproved && h.WorkDate >= run.Start && h.WorkDate <= run.End, cancellationToken).ConfigureAwait(false);
            foreach (var entry in entries)
            {
                weights[entry.ProjectId] += entry.HoursWorked;
            }

            return weights;
        }

        var approved = await costs.ListAsync(c => ids.Contains(c.ProjectId) && c.ApprovalStatus == PrjCostVocabulary.Approved && c.IncurredDate >= run.Start && c.IncurredDate <= run.End, cancellationToken).ConfigureAwait(false);
        foreach (var entry in approved)
        {
            weights[entry.ProjectId] += entry.TotalCost;
        }

        return weights;
    }

    private async Task PersistAsync(OverheadRun run, IReadOnlyList<PrjProject> candidates, Dictionary<Guid, decimal> amounts, CancellationToken cancellationToken)
    {
        var date = run.End;
        var prefix = run.RunKey + ":";
        var existing = (await ledger.ListAsync(l => l.SourceType == PrjLedgerVocabulary.OverheadAllocation && l.SourceDocumentId.StartsWith(prefix), cancellationToken).ConfigureAwait(false))
            .Where(l => l.SourceDocumentId.StartsWith(prefix, StringComparison.Ordinal))
            .ToList();
        var byDocument = existing.ToDictionary(l => l.SourceDocumentId, StringComparer.Ordinal);
        foreach (var stale in existing.Where(l => !amounts.ContainsKey(Guid.Parse(l.SourceDocumentId[prefix.Length..]))))
        {
            ledger.Remove(stale);
        }

        var baseCurrency = await rates.BaseCurrencyAsync(string.Empty, cancellationToken).ConfigureAwait(false);
        foreach (var (projectId, amount) in amounts)
        {
            var project = candidates.First(p => p.Id == projectId);
            var currency = project.Currency.ToUpperInvariant();
            var rate = await rates.RateAsync(currency, string.IsNullOrEmpty(baseCurrency) ? currency : baseCurrency, date, cancellationToken).ConfigureAwait(false);
            var documentId = prefix + projectId.ToString("D");
            var isNew = !byDocument.TryGetValue(documentId, out var line);
            line ??= new PrjCostLedgerEntry { ProjectId = projectId, SourceType = PrjLedgerVocabulary.OverheadAllocation, SourceDocumentId = documentId };
            line.WbsNodeId = null;
            line.CostCenterId = run.CostCenterId;
            line.SourceDocumentReference = run.RunKey;
            line.CommittedAmount = 0m;
            line.ActualAmount = rate > 0m ? FinancialEvm.Round(amount / rate) : amount;
            line.CurrencyCode = currency;
            line.ExchangeRate = rate;
            line.BaseCurrencyCommittedAmount = 0m;
            line.BaseCurrencyActualAmount = amount;
            line.PostingDate = date;
            if (isNew)
            {
                line.AssignCompany(project.CompanyId);
                await ledger.AddAsync(line, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                ledger.Update(line);
            }
        }
    }
}
