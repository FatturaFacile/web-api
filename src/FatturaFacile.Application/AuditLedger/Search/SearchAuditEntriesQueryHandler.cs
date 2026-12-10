// <copyright file="SearchAuditEntriesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Domain.AuditLedger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AuditLedger.Search;

/// <summary>
/// Handles <see cref="SearchAuditEntriesQuery"/>: the entries of the tenant that match the filters, newest first (by sequence), a
/// page after the cursor.
/// </summary>
/// <param name="entries">The ledger repository.</param>
/// <param name="executor">The query executor.</param>
/// <param name="presenter">The presenter of the entries.</param>
/// <param name="tenantProvider">The tenant scope.</param>
public sealed class SearchAuditEntriesQueryHandler(IRepository<AuditLedgerEntry> entries, IQueryExecutor executor, AuditEntryPresenter presenter, ITenantProvider tenantProvider)
    : IRequestHandler<SearchAuditEntriesQuery, AuditEntryPage>
{
    /// <inheritdoc/>
    public Task<AuditEntryPage> Handle(SearchAuditEntriesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AuditEntryPage> HandleCoreAsync(SearchAuditEntriesQuery request, CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId;
        var limit = AuditCursor.Limit(request.Limit, AuditCursor.DefaultLimit, AuditCursor.MaxLimit);
        var query = request.Filters.ApplyTo(entries.Query().Where(e => e.TenantId == tenantId));
        if (AuditCursor.Decode(request.Cursor) is { } after)
        {
            query = query.Where(e => e.Sequence < after);
        }

        var rows = await executor.ToListAsync(query.OrderByDescending(e => e.Sequence).Take(limit + 1), cancellationToken).ConfigureAwait(false);
        var page = rows.Take(limit).ToList();
        var presented = await presenter.PresentAsync([.. page], cancellationToken).ConfigureAwait(false);
        return new AuditEntryPage(presented, rows.Count > limit ? AuditCursor.Encode(page[^1].Sequence) : null, limit);
    }
}
