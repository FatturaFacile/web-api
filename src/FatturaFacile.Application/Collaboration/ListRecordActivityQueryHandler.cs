// <copyright file="ListRecordActivityQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AuditLedger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Handles <see cref="ListRecordActivityQuery"/>.</summary>
/// <param name="records">The record types.</param>
/// <param name="entries">The audit ledger.</param>
/// <param name="presenter">The presenter of the entries.</param>
/// <param name="grid">The grid engine.</param>
public sealed class ListRecordActivityQueryHandler(CollaborationRecords records, IRepository<AuditLedgerEntry> entries, AuditEntryPresenter presenter, IGridQuery grid)
    : IRequestHandler<ListRecordActivityQuery, GridResult<CollaborationActivityDto>>
{
    private static readonly GridColumnMap<AuditLedgerEntry> Columns = new GridColumnMap<AuditLedgerEntry>()
        .Add("id", e => e.Id)
        .Add("action", e => e.Action)
        .Add("module_code", e => e.ModuleCode)
        .Add("occurred_at", e => e.EventTimestamp);

    /// <inheritdoc/>
    public Task<GridResult<CollaborationActivityDto>> Handle(ListRecordActivityQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static CollaborationActivityDto Present(AuditLedgerEntry row, AuditEntryDto entry)
    {
        var actorId = row.ActorRef is null ? row.ActorUserId : null;
        var system = row.ActorUserId is null && row.ActorRef is null;
        var actor = system ? null : new CollaborationPersonDto(actorId, entry.DisplayActor);
        return new CollaborationActivityDto(row.Id, row.Action, row.ModuleCode, actor, AuditEntryPresenter.ChangedFields(entry.Changes), row.EventTimestamp);
    }

    private async Task<GridResult<CollaborationActivityDto>> HandleCoreAsync(ListRecordActivityQuery request, CancellationToken cancellationToken)
    {
        var (source, record) = await records.RequireAsync(request.RecordType, request.RecordId, cancellationToken).ConfigureAwait(false);
        var tenantId = records.TenantId();
        var types = source.LedgerTypes;
        var resourceId = record.Id.ToString("D");
        var rows = entries.Query()
            .Where(e => e.TenantId == tenantId && types.Contains(e.ResourceType) && e.ResourceId == resourceId)
            .OrderByDescending(e => e.Sequence);
        var result = await grid.ExecuteAsync(rows, Columns, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<CollaborationActivityDto>(result.Values!);
        }

        var page = result.Page!;
        var presented = await presenter.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        var items = page.Items.Zip(presented, Present).ToList();
        return GridResult.FromPage(new GridPagedResult<CollaborationActivityDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
