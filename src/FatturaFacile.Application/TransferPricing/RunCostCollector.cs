// <copyright file="RunCostCollector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TransferPricing;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Reads the non revenue controlling ledger entries of the shared cost centers that were not recharged yet.</summary>
/// <param name="entries">The controlling ledger.</param>
/// <param name="runs">The runs.</param>
/// <param name="lines">The run lines.</param>
/// <param name="executor">The query executor.</param>
public sealed class RunCostCollector(
    IRepository<ControllingLedgerEntry> entries,
    IRepository<TransferPricingRun> runs,
    IRepository<TransferPricingRunLine> lines,
    IQueryExecutor executor)
{
    private const string Revenue = "revenue";

    /// <summary>Collects the costs of a period.</summary>
    /// <param name="context">The run.</param>
    /// <param name="exceptRunId">A run whose costs do not count as charged.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The costs by posting date.</returns>
    public Task<IReadOnlyList<RunCost>> CollectAsync(RunContext context, Guid? exceptRunId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        return CollectCoreAsync(context, exceptRunId, cancellationToken);
    }

    /// <summary>Gets the sources that an approved or invoiced regular run already charged through one of the agreements.</summary>
    /// <param name="agreementIds">The agreements.</param>
    /// <param name="exceptRunId">A run to leave out.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The source identifiers.</returns>
    public Task<IReadOnlySet<string>> ChargedSourcesAsync(IReadOnlyList<Guid> agreementIds, Guid? exceptRunId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(agreementIds);
        return ChargedCoreAsync(agreementIds, exceptRunId, cancellationToken);
    }

    private async Task<IReadOnlyList<RunCost>> CollectCoreAsync(RunContext context, Guid? exceptRunId, CancellationToken cancellationToken)
    {
        Guid?[] centers = [.. context.Agreements.SelectMany(a => a.SharedCostCenterIds ?? []).Distinct().Cast<Guid?>()];
        if (centers.Length == 0)
        {
            return [];
        }

        var (from, to) = (context.From, context.To);
        var rows = await executor.ToListAsync(
            entries.Query()
                .Where(e => e.NatureType != Revenue && centers.Contains(e.CostCenterId) && e.Amount != 0m)
                .Where(e => e.PostingDate >= from && e.PostingDate <= to)
                .OrderBy(e => e.PostingDate)
                .ThenBy(e => e.Id),
            cancellationToken).ConfigureAwait(false);
        var charged = await ChargedCoreAsync([.. context.Agreements.Select(a => a.Id)], exceptRunId, cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows.Where(e => !charged.Contains(e.Id.ToString())).Select(e => new RunCost(
                e.Id.ToString(), e.SourceType, e.CostCenterId, e.AccountCode, e.NatureType, e.Description, e.PostingDate, e.Amount)),
        ];
    }

    private async Task<IReadOnlySet<string>> ChargedCoreAsync(IReadOnlyList<Guid> agreementIds, Guid? exceptRunId, CancellationToken cancellationToken)
    {
        var approved = await executor.ToListAsync(
            runs.Query()
                .Where(r => r.RunType == TransferPricingRunVocabulary.Regular
                    && (r.Status == TransferPricingRunVocabulary.Approved || r.Status == TransferPricingRunVocabulary.Invoiced)
                    && r.Id != exceptRunId)
                .Select(r => r.Id),
            cancellationToken).ConfigureAwait(false);
        if (approved.Count == 0)
        {
            return new HashSet<string>(StringComparer.Ordinal);
        }

        var sources = await executor.ToListAsync(
            lines.Query()
                .Where(l => approved.Contains(l.RunId) && agreementIds.Contains(l.AgreementId) && l.SourceReferenceType == TransferPricingRunVocabulary.LedgerSource)
                .Select(l => l.SourceReferenceId),
            cancellationToken).ConfigureAwait(false);
        return sources.OfType<string>().ToHashSet(StringComparer.Ordinal);
    }
}
