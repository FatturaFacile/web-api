// <copyright file="ListAuditArchiveQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Application.AuditLedger.Integrity;
using FatturaFacile.Domain.AuditLedger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AuditLedger.Archive;

/// <summary>
/// Handles <see cref="ListAuditArchiveQuery"/>.
/// </summary>
/// <param name="archive">The archive repository.</param>
/// <param name="executor">The query executor.</param>
/// <param name="presenter">The presenter of the entries.</param>
/// <param name="reader">The reader of the chain.</param>
/// <param name="verifier">The verifier.</param>
/// <param name="tenantProvider">The tenant scope.</param>
public sealed class ListAuditArchiveQueryHandler(
    IRepository<AuditLedgerArchiveEntry> archive,
    IQueryExecutor executor,
    AuditEntryPresenter presenter,
    AuditChainReader reader,
    AuditChainVerifier verifier,
    ITenantProvider tenantProvider)
    : IRequestHandler<ListAuditArchiveQuery, AuditArchiveResult>
{
    /// <summary>
    /// The default size of a page of the archive.
    /// </summary>
    public const int DefaultLimit = 100;

    /// <inheritdoc/>
    public Task<AuditArchiveResult> Handle(ListAuditArchiveQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static AuditVerificationDto Present(AuditVerificationResult result) =>
        new(
            result.Outcome,
            result.VerifiedEntries,
            result.BrokenAtSequence,
            result.MissingFromSequence is { } from ? new AuditMissingRangeDto(from, result.MissingToSequence) : null,
            result.Message);

    private static bool QueryVerify(string? text) =>
        text is not null && (string.Equals(text.Trim(), "1", StringComparison.Ordinal) || string.Equals(text.Trim(), "true", StringComparison.OrdinalIgnoreCase));

    private async Task<AuditArchiveResult> HandleCoreAsync(ListAuditArchiveQuery request, CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId ?? throw new InvalidOperationException("The audit ledger needs a tenant.");
        if (!Guid.TryParse(request.RestoreId, out var restoreId))
        {
            return new AuditArchiveResult(Restores: await RestoresAsync(tenantId, cancellationToken).ConfigureAwait(false), Page: null);
        }

        var limit = AuditCursor.Limit(request.Limit, DefaultLimit, ListAuditArchiveQueryValidator.MaxLimit);
        var offset = int.TryParse(request.Cursor, NumberStyles.None, CultureInfo.InvariantCulture, out var parsed) ? parsed : 0;
        var rows = await executor.ToListAsync(
            archive.Query()
                .Where(e => e.TenantId == tenantId && e.RestoreId == restoreId)
                .OrderBy(e => e.Sequence)
                .ThenBy(e => e.EventTimestamp)
                .ThenBy(e => e.EntryId)
                .Skip(offset)
                .Take(limit + 1),
            cancellationToken).ConfigureAwait(false);
        var presented = await presenter.PresentAsync([.. rows.Take(limit)], cancellationToken).ConfigureAwait(false);
        AuditVerificationDto? verification = null;
        if (QueryVerify(request.Verify))
        {
            var result = await verifier.VerifyAsync(reader.EntriesAsync(tenantId, restoreId, cancellationToken: cancellationToken), new Dictionary<long, string>(), cancellationToken).ConfigureAwait(false);
            verification = Present(result);
        }

        var next = rows.Count > limit ? (offset + limit).ToString(CultureInfo.InvariantCulture) : null;
        return new AuditArchiveResult(Restores: null, Page: new AuditArchivePage(presented, next, restoreId, verification));
    }

    private async Task<IReadOnlyList<AuditRestoreDto>> RestoresAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        var groups = await executor.ToListAsync(
            archive.Query()
                .Where(e => e.TenantId == tenantId)
                .GroupBy(e => e.RestoreId)
                .Select(g => new RestoreGroup(g.Key, g.Min(e => e.ArchivedAt), g.Count())),
            cancellationToken).ConfigureAwait(false);
        return [.. groups.OrderByDescending(g => g.ArchivedAt).Select(g => new AuditRestoreDto(g.RestoreId, AuditCanonicalJson.Iso(g.ArchivedAt), g.Entries))];
    }

    private sealed record RestoreGroup(Guid RestoreId, DateTime ArchivedAt, int Entries);
}
