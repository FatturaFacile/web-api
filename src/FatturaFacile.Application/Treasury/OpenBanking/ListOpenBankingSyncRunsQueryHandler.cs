// <copyright file="ListOpenBankingSyncRunsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.OpenBanking;

/// <summary>Handles <see cref="ListOpenBankingSyncRunsQuery"/>: at most <see cref="Limit"/> pulls.</summary>
/// <param name="runs">The pulls.</param>
public sealed class ListOpenBankingSyncRunsQueryHandler(IRepository<OpenBankingSyncRun> runs)
    : IRequestHandler<ListOpenBankingSyncRunsQuery, IReadOnlyList<OpenBankingSyncRunDto>>
{
    /// <summary>The most pulls listed.</summary>
    public const int Limit = 50;

    /// <inheritdoc/>
    public Task<IReadOnlyList<OpenBankingSyncRunDto>> Handle(ListOpenBankingSyncRunsQuery request, CancellationToken cancellationToken) =>
        HandleCoreAsync(cancellationToken);

    private async Task<IReadOnlyList<OpenBankingSyncRunDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var all = await runs.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return [.. all.OrderByDescending(r => r.StartedAt).ThenByDescending(r => r.Id).Take(Limit).Select(OpenBankingPresenter.Present)];
    }
}
