// <copyright file="AuditLedgerWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.AuditLedger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AuditLedger.Common;

/// <summary>
/// Appends hash-chained entries to the audit ledger. The entry gets the next sequence of the chain of the tenant and the keyed hash
/// that covers its content and the hash of its predecessor. Entries written in the same unit of work before it is saved are chained
/// in order. A concurrent writer that takes the same sequence is refused by the unique index of the chain.
/// </summary>
/// <param name="entries">The ledger repository.</param>
/// <param name="executor">The query executor.</param>
/// <param name="hasher">The hasher.</param>
/// <param name="tenantProvider">The tenant scope.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="client">The client of the request.</param>
/// <param name="clock">The clock.</param>
public sealed class AuditLedgerWriter(
    IRepository<AuditLedgerEntry> entries,
    IQueryExecutor executor,
    AuditChainHasher hasher,
    ITenantProvider tenantProvider,
    ICurrentUserService currentUser,
    IClientInfo client,
    IDateTimeProvider clock) : IAuditLedger
{
    private const int ActionMaxLength = 50;
    private const int ResourceTypeMaxLength = 60;
    private const int ResourceIdMaxLength = 64;
    private const int ModuleMaxLength = 30;

    private (Guid TenantId, long Sequence, string Hash)? _pending;

    /// <inheritdoc/>
    public Task AppendAsync(AppendAuditEntry entry, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return AppendCoreAsync(entry, cancellationToken);
    }

    private static string Limit(string value, int length) => value.Length > length ? value[..length] : value;

    private static string? Changes(IReadOnlyDictionary<string, object?>? before, IReadOnlyDictionary<string, object?>? after)
    {
        if (before is null && after is null)
        {
            return null;
        }

        var document = new JsonObject
        {
            ["old"] = JsonSerializer.SerializeToNode(before ?? new Dictionary<string, object?>(StringComparer.Ordinal)),
            ["new"] = JsonSerializer.SerializeToNode(after ?? new Dictionary<string, object?>(StringComparer.Ordinal)),
        };
        return AuditCanonicalJson.Serialize(document);
    }

    private async Task AppendCoreAsync(AppendAuditEntry entry, CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId ?? throw new InvalidOperationException("The audit ledger needs a tenant.");
        var action = Limit(entry.Action.Trim().ToUpperInvariant(), ActionMaxLength);
        var module = Limit(entry.ModuleCode.Trim().ToUpperInvariant(), ModuleMaxLength);
        var actorUserId = currentUser.UserId;
        var content = new AuditEntryContent(
            tenantId,
            tenantId,
            clock.UtcNow,
            module,
            action,
            Limit(entry.ResourceType.Trim(), ResourceTypeMaxLength),
            Limit(entry.ResourceId.Trim(), ResourceIdMaxLength),
            actorUserId,
            entry.ActorType ?? (actorUserId is null ? AuditActorTypes.System : AuditActorTypes.User),
            ActorRef: null,
            ImpersonatorRef: (currentUser as IImpersonationContext)?.ActorId?.ToString("D"),
            Channel: "api",
            RequestId: null,
            entry.Category ?? AuditCategories.Infer(action, module),
            Changes(entry.Before, entry.After),
            ContextJson: null,
            AuditIp.Truncate(client.IpAddress),
            client.UserAgent);

        var (sequence, previousHash, keyVersion) = await NextAsync(tenantId, cancellationToken).ConfigureAwait(false);
        var hash = hasher.Hash(AuditHashInput.From(content, sequence, keyVersion), previousHash);
        await entries.AddAsync(AuditLedgerEntry.Create(content, sequence, keyVersion, previousHash, hash), cancellationToken).ConfigureAwait(false);
        _pending = (tenantId, sequence, hash);
    }

    private async Task<(long Sequence, string PreviousHash, int KeyVersion)> NextAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        var keyVersion = hasher.ActiveVersion;
        if (_pending is { } pending && pending.TenantId == tenantId)
        {
            return (pending.Sequence + 1, pending.Hash, keyVersion);
        }

        var tail = await executor.ToListAsync(entries.Query().Where(e => e.TenantId == tenantId).OrderByDescending(e => e.Sequence).Take(1), cancellationToken).ConfigureAwait(false);
        return tail.Count == 0
            ? (1L, hasher.Genesis(tenantId, keyVersion), keyVersion)
            : (tail[0].Sequence + 1, tail[0].RecordHash, keyVersion);
    }
}
