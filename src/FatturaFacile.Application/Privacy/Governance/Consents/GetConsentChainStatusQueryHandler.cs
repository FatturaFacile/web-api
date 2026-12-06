// <copyright file="GetConsentChainStatusQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Governance.Consents;

/// <summary>
/// Handles <see cref="GetConsentChainStatusQuery"/> (Laravel "ConsentLedgerService::firstBrokenSequence").
/// </summary>
/// <param name="entries">The ledger repository.</param>
public sealed class GetConsentChainStatusQueryHandler(IRepository<ConsentLedgerEntry> entries)
    : IRequestHandler<GetConsentChainStatusQuery, ConsentChainStatusDto>
{
    /// <inheritdoc/>
    public Task<ConsentChainStatusDto> Handle(GetConsentChainStatusQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<ConsentChainStatusDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var ledger = await entries.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var broken = ConsentLedgerEntry.FirstBrokenSequence(ledger.OrderBy(e => e.Sequence));
        return new ConsentChainStatusDto(broken is null, broken);
    }
}
