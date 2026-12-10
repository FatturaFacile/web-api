// <copyright file="AuditLedgerEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AuditLedger;

/// <summary>
/// An entry of the probative audit ledger (table "enterprise_audit_ledger"): append only, chained per tenant with a keyed hash. No
/// operation edits or deletes an entry.
/// </summary>
public sealed class AuditLedgerEntry : IEntity, ITenantEntity, IAuditLedgerRow
{
    /// <summary>
    /// The version of the keyed (HMAC) hash algorithm.
    /// </summary>
    public const int KeyedHashVersion = 2;

    /// <summary>
    /// The length of a hash in hexadecimal digits.
    /// </summary>
    public const int HashLength = 64;

    private AuditLedgerEntry()
    {
        ModuleCode = string.Empty;
        Action = string.Empty;
        ResourceType = string.Empty;
        ResourceId = string.Empty;
        ActorType = AuditActorTypes.System;
        PreviousHash = string.Empty;
        RecordHash = string.Empty;
    }

    /// <inheritdoc/>
    public Guid Id { get; private set; }

    /// <inheritdoc/>
    public Guid EntryId => Id;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid CompanyId { get; private set; }

    /// <inheritdoc/>
    public DateTime EventTimestamp { get; private set; }

    /// <inheritdoc/>
    public string ModuleCode { get; private set; }

    /// <inheritdoc/>
    public string Action { get; private set; }

    /// <inheritdoc/>
    public string ResourceType { get; private set; }

    /// <inheritdoc/>
    public string ResourceId { get; private set; }

    /// <inheritdoc/>
    public Guid? ActorUserId { get; private set; }

    /// <inheritdoc/>
    public string ActorType { get; private set; }

    /// <inheritdoc/>
    public string? ActorRef { get; private set; }

    /// <inheritdoc/>
    public string? ImpersonatorRef { get; private set; }

    /// <inheritdoc/>
    public string? Channel { get; private set; }

    /// <inheritdoc/>
    public string? RequestId { get; private set; }

    /// <inheritdoc/>
    public string? Category { get; private set; }

    /// <inheritdoc/>
    public string? ChangesJson { get; private set; }

    /// <inheritdoc/>
    public string? ContextJson { get; private set; }

    /// <inheritdoc/>
    public string? IpAddress { get; private set; }

    /// <inheritdoc/>
    public string? UserAgent { get; private set; }

    /// <inheritdoc/>
    public long Sequence { get; private set; }

    /// <inheritdoc/>
    public int KeyVersion { get; private set; }

    /// <inheritdoc/>
    public int HashVersion { get; private set; }

    /// <inheritdoc/>
    public string PreviousHash { get; private set; }

    /// <inheritdoc/>
    public string RecordHash { get; private set; }

    /// <summary>
    /// Creates the next entry of a chain.
    /// </summary>
    /// <param name="content">What the entry records.</param>
    /// <param name="sequence">The position in the chain (the previous position plus one).</param>
    /// <param name="keyVersion">The version of the key of the hash.</param>
    /// <param name="previousHash">The hash of the previous entry, or the genesis hash.</param>
    /// <param name="recordHash">The hash of the entry.</param>
    /// <returns>The entry.</returns>
    public static AuditLedgerEntry Create(AuditEntryContent content, long sequence, int keyVersion, string previousHash, string recordHash)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentOutOfRangeException.ThrowIfLessThan(sequence, 1L);
        ArgumentException.ThrowIfNullOrWhiteSpace(previousHash);
        ArgumentException.ThrowIfNullOrWhiteSpace(recordHash);
        return new AuditLedgerEntry
        {
            Id = Guid.CreateVersion7(),
            TenantId = content.TenantId,
            CompanyId = content.CompanyId,
            EventTimestamp = content.EventTimestamp,
            ModuleCode = content.ModuleCode,
            Action = content.Action,
            ResourceType = content.ResourceType,
            ResourceId = content.ResourceId,
            ActorUserId = content.ActorUserId,
            ActorType = content.ActorType,
            ActorRef = content.ActorRef,
            ImpersonatorRef = content.ImpersonatorRef,
            Channel = content.Channel,
            RequestId = content.RequestId,
            Category = content.Category,
            ChangesJson = content.ChangesJson,
            ContextJson = content.ContextJson,
            IpAddress = content.IpAddress,
            UserAgent = content.UserAgent,
            Sequence = sequence,
            KeyVersion = keyVersion,
            HashVersion = KeyedHashVersion,
            PreviousHash = previousHash,
            RecordHash = recordHash,
        };
    }

    /// <inheritdoc/>
    public void EnsureIdentity()
    {
        if (Id == Guid.Empty)
        {
            Id = Guid.CreateVersion7();
        }
    }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
