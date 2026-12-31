// <copyright file="IntercompanyJournalReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Reads the rows of the elimination journal of a run and builds it.
/// </summary>
/// <param name="store">The run rows.</param>
/// <param name="adjustments">The adjustments of the runs.</param>
/// <param name="manual">The manual adjustments.</param>
public sealed class IntercompanyJournalReader(
    ConsolidationRunStore store,
    IRepository<ConsolidationAdjustment> adjustments,
    IRepository<IntercompanyManualAdjustment> manual)
{
    /// <summary>Reads the journal.</summary>
    /// <param name="run">The run.</param>
    /// <param name="type">The elimination type to keep, if any.</param>
    /// <param name="entityTenantId">The entity to keep, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal.</returns>
    public Task<IntercompanyEliminationLedgerDto> ReadAsync(ConsolidationRun run, string? type, Guid? entityTenantId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        return ReadCoreAsync(run, type, entityTenantId, cancellationToken);
    }

    private async Task<IntercompanyEliminationLedgerDto> ReadCoreAsync(ConsolidationRun run, string? type, Guid? entityTenantId, CancellationToken cancellationToken) =>
        IntercompanyEliminationJournal.Build(
            run,
            await store.BalancesAsync(run.Id, cancellationToken).ConfigureAwait(false),
            await adjustments.ListAsync(a => a.RunId == run.Id, cancellationToken).ConfigureAwait(false),
            await store.LinesAsync(run.Id, cancellationToken).ConfigureAwait(false),
            await manual.ListAsync(m => m.RunId == run.Id && m.Status == IntercompanyVocabulary.Active, cancellationToken).ConfigureAwait(false),
            type,
            entityTenantId);
}
