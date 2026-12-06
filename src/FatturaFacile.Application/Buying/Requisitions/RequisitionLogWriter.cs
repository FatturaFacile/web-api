// <copyright file="RequisitionLogWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Appends entries to the immutable approval history of a requisition.
/// </summary>
/// <param name="logs">The log repository.</param>
/// <param name="clock">The clock.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class RequisitionLogWriter(IRepository<RequisitionApprovalLog> logs, IDateTimeProvider clock, ITenantProvider tenants)
{
    /// <summary>
    /// Appends an entry.
    /// </summary>
    /// <param name="requisition">The requisition.</param>
    /// <param name="entry">The entry values.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the entry is queued.</returns>
    public Task AppendAsync(PurchaseRequisition requisition, RequisitionLogEntry entry, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(requisition);
        ArgumentNullException.ThrowIfNull(entry);
        var log = new RequisitionApprovalLog(requisition.Id, entry.StepLevel, entry.Action, entry.Channel, clock.UtcNow);
        log.AssignTenant(requisition.TenantId ?? tenants.TenantId);
        log.SetDetails(entry.ActorUserId, entry.Comment, entry.IpAddress, entry.UserAgent, entry.Metadata);
        return logs.AddAsync(log, cancellationToken);
    }
}
