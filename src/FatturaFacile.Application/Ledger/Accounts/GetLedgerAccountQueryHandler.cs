// <copyright file="GetLedgerAccountQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Accounts;

/// <summary>
/// Handles <see cref="GetLedgerAccountQuery"/> (Laravel "GetAccountDetailHandler").
/// </summary>
/// <param name="accounts">The account repository.</param>
/// <param name="mappings">The mapping repository.</param>
/// <param name="postings">The posting checker.</param>
/// <param name="presenter">The account presenter.</param>
public sealed class GetLedgerAccountQueryHandler(
    IRepository<LedgerAccount> accounts,
    IRepository<LedgerAccountMapping> mappings,
    IAccountPostingChecker postings,
    LedgerAccountPresenter presenter) : IRequestHandler<GetLedgerAccountQuery, LedgerAccountDetailDto>
{
    /// <inheritdoc/>
    public Task<LedgerAccountDetailDto> Handle(GetLedgerAccountQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static List<LedgerBreadcrumbDto> Breadcrumbs(LedgerAccount account, IReadOnlyDictionary<Guid, LedgerAccount> byId)
    {
        var path = new List<LedgerBreadcrumbDto>();
        var visited = new HashSet<Guid>();
        var cursor = (LedgerAccount?)account;
        while (cursor is not null && visited.Add(cursor.Id))
        {
            path.Insert(0, new LedgerBreadcrumbDto(cursor.Id, cursor.AccountCode, cursor.Name));
            cursor = cursor.ParentAccountId is { } parent && byId.TryGetValue(parent, out var next) ? next : null;
        }

        return path;
    }

    private async Task<LedgerAccountDetailDto> HandleCoreAsync(GetLedgerAccountQuery request, CancellationToken cancellationToken)
    {
        var account = await accounts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw LedgerErrors.AccountMissing();
        var all = await accounts.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var byId = all.GroupBy(a => a.Id).ToDictionary(g => g.Key, g => g.First());
        var outgoing = await mappings.ListAsync(m => m.SourceAccountId == account.Id, cancellationToken).ConfigureAwait(false);
        var incoming = await mappings.ListAsync(m => m.TargetAccountId == account.Id, cancellationToken).ConfigureAwait(false);
        var codes = await presenter.CodesForAsync([account], cancellationToken).ConfigureAwait(false);
        var dto = LedgerAccountPresenter.ToDto(
            account,
            codes,
            [.. outgoing.Select(m => LedgerAccountPresenter.ToDto(m))],
            [.. incoming.Select(m => LedgerAccountPresenter.ToDto(m, byId.GetValueOrDefault(m.SourceAccountId)))]);
        var hasPostings = await postings.HasPostingsAsync(account.Id, cancellationToken).ConfigureAwait(false);
        return new LedgerAccountDetailDto(dto, Breadcrumbs(account, byId), hasPostings);
    }
}
