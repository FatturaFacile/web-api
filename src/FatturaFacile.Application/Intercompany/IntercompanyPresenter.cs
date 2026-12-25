// <copyright file="IntercompanyPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Intercompany;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Turns links into their DTOs, with the names of the entities.
/// </summary>
/// <param name="scope">The names of the entities.</param>
/// <param name="mapper">The mapper.</param>
public sealed class IntercompanyPresenter(IntercompanyGroupScope scope, IMapper mapper)
{
    /// <summary>Presents transaction links.</summary>
    /// <param name="links">The links.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTOs.</returns>
    public Task<IReadOnlyList<IntercompanyTransactionDto>> TransactionsAsync(IReadOnlyList<IntercompanyTransactionLink> links, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(links);
        return TransactionsCoreAsync(links, cancellationToken);
    }

    /// <summary>Presents one transaction link.</summary>
    /// <param name="link">The link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTO.</returns>
    public async Task<IntercompanyTransactionDto> TransactionAsync(IntercompanyTransactionLink link, CancellationToken cancellationToken) =>
        (await TransactionsAsync([link], cancellationToken).ConfigureAwait(false))[0];

    /// <summary>Presents party links.</summary>
    /// <param name="links">The links.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTOs.</returns>
    public Task<IReadOnlyList<IntercompanyPartyLinkDto>> PartyLinksAsync(IReadOnlyList<IntercompanyPartyLink> links, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(links);
        return PartyLinksCoreAsync(links, cancellationToken);
    }

    private async Task<IReadOnlyList<IntercompanyTransactionDto>> TransactionsCoreAsync(IReadOnlyList<IntercompanyTransactionLink> links, CancellationToken cancellationToken)
    {
        var names = await scope.NamesAsync([.. links.SelectMany(l => new[] { l.SourceTenantId, l.MirrorTenantId }).Distinct()], cancellationToken).ConfigureAwait(false);
        return
        [
            .. links.Select(l => mapper.Map<IntercompanyTransactionDto>(l) with
            {
                SourceTenantName = names.GetValueOrDefault(l.SourceTenantId) ?? string.Empty,
                MirrorTenantName = names.GetValueOrDefault(l.MirrorTenantId) ?? string.Empty,
            }),
        ];
    }

    private async Task<IReadOnlyList<IntercompanyPartyLinkDto>> PartyLinksCoreAsync(IReadOnlyList<IntercompanyPartyLink> links, CancellationToken cancellationToken)
    {
        var names = await scope.NamesAsync([.. links.SelectMany(l => new[] { l.EntityTenantId, l.CounterpartyTenantId }).Distinct()], cancellationToken).ConfigureAwait(false);
        return
        [
            .. links.Select(l => mapper.Map<IntercompanyPartyLinkDto>(l) with
            {
                EntityName = names.GetValueOrDefault(l.EntityTenantId),
                CounterpartyName = names.GetValueOrDefault(l.CounterpartyTenantId),
            }),
        ];
    }
}
