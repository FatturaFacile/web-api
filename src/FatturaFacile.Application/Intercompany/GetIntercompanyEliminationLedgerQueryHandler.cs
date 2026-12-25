// <copyright file="GetIntercompanyEliminationLedgerQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="GetIntercompanyEliminationLedgerQuery"/>.
/// </summary>
/// <param name="access">The run access.</param>
/// <param name="store">The run rows.</param>
/// <param name="adjustments">The adjustments of the runs.</param>
/// <param name="manual">The manual adjustments.</param>
public sealed class GetIntercompanyEliminationLedgerQueryHandler(
    IntercompanyRunAccess access,
    ConsolidationRunStore store,
    IRepository<ConsolidationAdjustment> adjustments,
    IRepository<IntercompanyManualAdjustment> manual)
    : IRequestHandler<GetIntercompanyEliminationLedgerQuery, IntercompanyEliminationLedgerDto>
{
    /// <inheritdoc />
    public Task<IntercompanyEliminationLedgerDto> Handle(GetIntercompanyEliminationLedgerQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyEliminationLedgerDto> HandleCoreAsync(GetIntercompanyEliminationLedgerQuery request, CancellationToken cancellationToken)
    {
        var (run, _) = await access.GetAsync(request.RunId, cancellationToken).ConfigureAwait(false);
        return IntercompanyEliminationJournal.Build(
            run,
            await store.BalancesAsync(run.Id, cancellationToken).ConfigureAwait(false),
            await adjustments.ListAsync(a => a.RunId == run.Id, cancellationToken).ConfigureAwait(false),
            await store.LinesAsync(run.Id, cancellationToken).ConfigureAwait(false),
            await manual.ListAsync(m => m.RunId == run.Id && m.Status == IntercompanyVocabulary.Active, cancellationToken).ConfigureAwait(false),
            request.Type,
            request.EntityTenantId);
    }
}
