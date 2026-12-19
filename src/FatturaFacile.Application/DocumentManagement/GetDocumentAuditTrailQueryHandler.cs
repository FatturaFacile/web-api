// <copyright file="GetDocumentAuditTrailQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Domain.AuditLedger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="GetDocumentAuditTrailQuery"/>.</summary>
/// <param name="entries">The ledger entries.</param>
/// <param name="executor">The query executor.</param>
/// <param name="presenter">The ledger presenter.</param>
/// <param name="access">The access rules.</param>
/// <param name="finder">The document finder.</param>
/// <param name="tenant">The tenant.</param>
public sealed class GetDocumentAuditTrailQueryHandler(
    IRepository<AuditLedgerEntry> entries,
    IQueryExecutor executor,
    AuditEntryPresenter presenter,
    DmsAccess access,
    DmsDocumentFinder finder,
    ITenantProvider tenant)
    : IRequestHandler<GetDocumentAuditTrailQuery, IReadOnlyList<ResourceHistoryItemDto>>
{
    /// <summary>The most entries a trail lists.</summary>
    public const int Limit = 500;

    /// <inheritdoc/>
    public Task<IReadOnlyList<ResourceHistoryItemDto>> Handle(GetDocumentAuditTrailQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static ResourceHistoryItemDto Item(AuditEntryDto entry) =>
        new(
            entry.Id,
            entry.Sequence,
            entry.OccurredAt,
            entry.Action,
            entry.Category,
            entry.DisplayActor,
            entry.DisplayImpersonator,
            entry.Context["channel"]?.GetValue<string>(),
            AuditEntryPresenter.ChangedFields(entry.Changes),
            entry.Changes);

    private async Task<IReadOnlyList<ResourceHistoryItemDto>> HandleCoreAsync(GetDocumentAuditTrailQuery request, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var document = await finder.RequireVisibleAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        if (!viewer.IsManager && document.CreatedBy != viewer.UserId)
        {
            throw DmsDocumentErrors.AuditTrailForbidden();
        }

        var tenantId = tenant.TenantId;
        var resourceId = document.Id.ToString("D");
        var rows = await executor.ToListAsync(
            entries.Query()
                .Where(e => e.TenantId == tenantId && e.ResourceType == DmsAudit.ResourceType && e.ResourceId == resourceId)
                .OrderByDescending(e => e.Sequence)
                .Take(Limit),
            cancellationToken).ConfigureAwait(false);
        var presented = await presenter.PresentAsync([.. rows], cancellationToken).ConfigureAwait(false);
        return [.. presented.Select(Item)];
    }
}
