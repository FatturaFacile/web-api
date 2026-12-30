// <copyright file="RunWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TransferPricing;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Reads stored runs for change and stores their totals and lines.</summary>
/// <param name="runs">The runs.</param>
/// <param name="lines">The run lines.</param>
/// <param name="simulator">The simulator.</param>
public sealed class RunWriter(IRepository<TransferPricingRun> runs, IRepository<TransferPricingRunLine> lines, RunSimulator simulator)
{
    /// <summary>Gets the code of the next run of a fiscal year.</summary>
    /// <param name="year">The fiscal year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The code.</returns>
    public async Task<string> NextCodeAsync(int year, CancellationToken cancellationToken)
    {
        var sequence = (await runs.ListAsync(r => r.FiscalYear == year, cancellationToken).ConfigureAwait(false)).Count + 1;
        return string.Create(CultureInfo.InvariantCulture, $"TP-{year}-{sequence:D4}");
    }

    /// <summary>Reads a run of the active tenant.</summary>
    /// <param name="id">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked run.</returns>
    /// <exception cref="EntityNotFoundException">The run does not exist.</exception>
    public async Task<TransferPricingRun> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await runs.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw TransferPricingErrors.RunNotFound();

    /// <summary>Reads a regular run that can still be changed.</summary>
    /// <param name="id">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked run.</returns>
    /// <exception cref="BusinessRuleViolationException">The run can no longer be changed.</exception>
    public async Task<TransferPricingRun> RequireEditableAsync(Guid id, CancellationToken cancellationToken)
    {
        var run = await RequireAsync(id, cancellationToken).ConfigureAwait(false);
        var open = string.Equals(run.Status, TransferPricingRunVocabulary.Simulated, StringComparison.Ordinal)
            || string.Equals(run.Status, TransferPricingRunVocabulary.Draft, StringComparison.Ordinal);
        return open && string.Equals(run.RunType, TransferPricingRunVocabulary.Regular, StringComparison.Ordinal)
            ? run
            : throw TransferPricingErrors.RunNotEditable();
    }

    /// <summary>Stages the totals and lines of an allocation.</summary>
    /// <param name="run">The run.</param>
    /// <param name="allocation">The allocation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the lines are staged.</returns>
    public Task ApplyAsync(TransferPricingRun run, RunAllocation allocation, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(allocation);
        return ApplyCoreAsync(run, allocation, cancellationToken);
    }

    /// <summary>Rebuilds the lines of an editable run from the ledger, keeping the manual overrides.</summary>
    /// <param name="run">The tracked run.</param>
    /// <param name="change">A further override by source.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the run is staged.</returns>
    public Task RecalculateAsync(TransferPricingRun run, (string SourceId, RunOverride Override)? change, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        return RecalculateCoreAsync(run, change, cancellationToken);
    }

    private async Task ApplyCoreAsync(TransferPricingRun run, RunAllocation allocation, CancellationToken cancellationToken)
    {
        var figures = RunFigures.Of(allocation.Lines);
        run.TotalRawCosts = allocation.TotalRaw;
        run.ExcludedShareholderCosts = figures.Excluded;
        run.PassthroughCosts = figures.PassThrough;
        run.EligibleCostBase = figures.Eligible;
        run.AppliedMarkupAmount = figures.Markup;
        run.TotalRechargeAmount = figures.Recharge;
        foreach (var line in allocation.Lines)
        {
            line.RunId = run.Id;
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task RecalculateCoreAsync(TransferPricingRun run, (string SourceId, RunOverride Override)? change, CancellationToken cancellationToken)
    {
        var runId = run.Id;
        var stored = await lines.ListAsync(l => l.RunId == runId, cancellationToken).ConfigureAwait(false);
        var overrides = new Dictionary<string, RunOverride>(StringComparer.Ordinal);
        foreach (var line in stored.Where(l => l.OverrideNote is not null && l.SourceReferenceId is not null))
        {
            overrides[line.SourceReferenceId!] = new RunOverride(line.CostClassification, line.OverrideNote!);
        }

        if (change is { } added)
        {
            if (!stored.Any(l => string.Equals(l.SourceReferenceId, added.SourceId, StringComparison.Ordinal)))
            {
                throw TransferPricingErrors.SourceNotInRun();
            }

            overrides[added.SourceId] = added.Override;
        }

        var input = new RunInput(
            run.PeriodStart, run.PeriodEnd, run.PeriodKind, [.. (run.AgreementIds ?? []).Cast<Guid?>()], run.ExchangeRate, run.Currency, run.Notes, Overrides: null);
        var context = await simulator.ResolveAsync(input, cancellationToken).ConfigureAwait(false);
        var allocation = await simulator.ComputeAsync(context with { Overrides = overrides }, runId, cancellationToken).ConfigureAwait(false);
        foreach (var line in stored)
        {
            lines.Remove(line);
        }

        await ApplyCoreAsync(run, allocation, cancellationToken).ConfigureAwait(false);
        run.Version++;
        runs.Update(run);
    }
}
