// <copyright file="GetResourceHistoryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.AuditLedger;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AuditLedger.History;

/// <summary>
/// Handles <see cref="GetResourceHistoryQuery"/>: refuses a member who may not read the module of the record type, then lists the
/// entries of the record with the readable changes.
/// </summary>
/// <param name="entries">The ledger repository.</param>
/// <param name="executor">The query executor.</param>
/// <param name="presenter">The presenter of the entries.</param>
/// <param name="gate">The module access gate.</param>
/// <param name="tenantProvider">The tenant scope.</param>
/// <param name="currentUser">The current user.</param>
public sealed class GetResourceHistoryQueryHandler(
    IRepository<AuditLedgerEntry> entries,
    IQueryExecutor executor,
    AuditEntryPresenter presenter,
    IModuleAccessGate gate,
    ITenantProvider tenantProvider,
    ICurrentUserService currentUser)
    : IRequestHandler<GetResourceHistoryQuery, IReadOnlyList<ResourceHistoryItemDto>>
{
    /// <summary>
    /// The most entries a history lists.
    /// </summary>
    public const int Limit = 500;

    /// <inheritdoc/>
    public Task<IReadOnlyList<ResourceHistoryItemDto>> Handle(GetResourceHistoryQuery request, CancellationToken cancellationToken)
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

    private async Task<IReadOnlyList<ResourceHistoryItemDto>> HandleCoreAsync(GetResourceHistoryQuery request, CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId;
        var module = AuditResourceTypes.Module(request.ResourceType);
        if (module is null || tenantId is null || !await gate.AllowsAsync(currentUser.UserId, tenantId, module, ModuleAccessLevel.Read, cancellationToken).ConfigureAwait(false))
        {
            throw AuditLedgerErrors.Forbidden();
        }

        var types = AuditResourceTypes.Candidates(request.ResourceType);
        var resourceId = request.ResourceId.Trim();
        var rows = await executor.ToListAsync(
            entries.Query()
                .Where(e => e.TenantId == tenantId && types.Contains(e.ResourceType) && e.ResourceId == resourceId)
                .OrderByDescending(e => e.Sequence)
                .Take(Limit),
            cancellationToken).ConfigureAwait(false);
        var presented = await presenter.PresentAsync([.. rows], cancellationToken).ConfigureAwait(false);
        return [.. presented.Select(Item)];
    }
}
