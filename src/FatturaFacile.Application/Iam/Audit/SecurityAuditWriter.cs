// <copyright file="SecurityAuditWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Iam.Audit;

/// <summary>
/// Appends hash-chained entries to the security audit trail. The chain is per tenant; entries without a tenant start
/// from the genesis hash. Concurrent writers of one tenant may fork the chain, which a verification reports.
/// </summary>
/// <param name="entries">The audit repository.</param>
/// <param name="chain">The cross-tenant reader of the chain that is appended to.</param>
/// <param name="tenantProvider">The tenant scope.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="client">The client of the request.</param>
/// <param name="clock">The clock.</param>
public sealed class SecurityAuditWriter(
    IRepository<SecurityAuditEntry> entries,
    ICrossTenantReader<SecurityAuditEntry> chain,
    ITenantProvider tenantProvider,
    ICurrentUserService currentUser,
    IClientInfo client,
    IDateTimeProvider clock) : ISecurityAuditWriter
{
    /// <inheritdoc/>
    public Task RecordAsync(SecurityAuditRecord record, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(record);
        return RecordCoreAsync(record, cancellationToken);
    }

    private async Task RecordCoreAsync(SecurityAuditRecord record, CancellationToken cancellationToken)
    {
        var tenantId = record.TenantId ?? tenantProvider.TenantId;
        var entry = new SecurityAuditEntry(record.EventType, record.Success ? "success" : "failure", clock.UtcNow);
        entry.AssignTenant(tenantId);
        entry.Describe(
            record.SubjectUserId ?? currentUser.UserId,
            (currentUser as IImpersonationContext)?.ActorId ?? currentUser.UserId,
            record.AuthMethod,
            record.MfaMethod,
            record.Reason,
            client.IpAddress,
            client.UserAgent);
        var sequence = 1L;
        var previousHash = SecurityAuditEntry.GenesisHash;
        if (tenantId is not null)
        {
            // The chain of a tenant is read explicitly, also when the event happens outside of a tenant request.
            var count = await chain.CountAsync(e => e.TenantId == tenantId, cancellationToken).ConfigureAwait(false);
            if (count > 0)
            {
                var last = await chain.ListAsync(e => e.TenantId == tenantId && e.Sequence == count, cancellationToken).ConfigureAwait(false);
                sequence = count + 1L;
                previousHash = last.Count > 0 ? last[0].CurrentHash : previousHash;
            }
        }

        entry.Chain(sequence, previousHash);
        await entries.AddAsync(entry, cancellationToken).ConfigureAwait(false);
    }
}
