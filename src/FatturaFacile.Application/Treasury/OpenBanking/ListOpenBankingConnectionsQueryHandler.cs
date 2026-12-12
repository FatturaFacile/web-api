// <copyright file="ListOpenBankingConnectionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.OpenBanking;

/// <summary>Handles <see cref="ListOpenBankingConnectionsQuery"/>.</summary>
/// <param name="consents">The consents.</param>
/// <param name="runs">The pulls.</param>
/// <param name="clock">The clock.</param>
public sealed class ListOpenBankingConnectionsQueryHandler(
    IRepository<OpenBankingConsent> consents,
    IRepository<OpenBankingSyncRun> runs,
    IDateTimeProvider clock)
    : IRequestHandler<ListOpenBankingConnectionsQuery, IReadOnlyList<OpenBankingConnectionDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<OpenBankingConnectionDto>> Handle(ListOpenBankingConnectionsQuery request, CancellationToken cancellationToken) =>
        HandleCoreAsync(cancellationToken);

    private async Task<IReadOnlyList<OpenBankingConnectionDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var all = await consents.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var latest = (await runs.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false))
            .GroupBy(r => r.ConsentId)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(r => r.StartedAt).ThenByDescending(r => r.Id).First());
        var now = clock.UtcNow;
        var rows = all
            .OrderByDescending(c => c.CreatedAt)
            .ThenByDescending(c => c.Id)
            .Select(c => new OpenBankingConnectionDto(
                c.Id,
                c.Driver,
                c.Iban,
                c.Status,
                c.IsActiveAt(now),
                c.ExpiresAt,
                latest.TryGetValue(c.Id, out var run) ? OpenBankingPresenter.Present(run) : null));
        return [.. rows];
    }
}
