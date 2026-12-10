// <copyright file="AuditLedgerArchiveEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AuditLedger;

/// <summary>
/// An entry of the audit ledger carried by a restored backup (table "enterprise_audit_ledger_archive"): a restore never replaces the
/// active ledger, the entries of the backup are archived next to it and can be verified on their own.
/// </summary>
public sealed class AuditLedgerArchiveEntry : IEntity, ITenantEntity, IAuditLedgerRow
{
    private AuditLedgerArchiveEntry()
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

    /// <summary>
    /// Gets the restore the entry came with.
    /// </summary>
    public Guid RestoreId { get; private set; }

    /// <summary>
    /// Gets the user that restored the backup.
    /// </summary>
    public Guid? ArchivedBy { get; private set; }

    /// <summary>
    /// Gets the instant the entry was archived (UTC).
    /// </summary>
    public DateTime ArchivedAt { get; private set; }

    /// <inheritdoc/>
    public Guid EntryId { get; private set; }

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
    /// Archives a copy of an entry of a restored backup.
    /// </summary>
    /// <param name="row">The entry of the backup.</param>
    /// <param name="restoreId">The restore.</param>
    /// <param name="archivedBy">The user that restored the backup.</param>
    /// <param name="archivedAt">The instant (UTC).</param>
    /// <returns>The archive entry.</returns>
    public static AuditLedgerArchiveEntry From(IAuditLedgerRow row, Guid restoreId, Guid? archivedBy, DateTime archivedAt)
    {
        ArgumentNullException.ThrowIfNull(row);
        return new AuditLedgerArchiveEntry
        {
            Id = Guid.CreateVersion7(),
            RestoreId = restoreId,
            ArchivedBy = archivedBy,
            ArchivedAt = archivedAt,
            EntryId = row.EntryId,
            TenantId = row.TenantId,
            CompanyId = row.CompanyId,
            EventTimestamp = row.EventTimestamp,
            ModuleCode = row.ModuleCode,
            Action = row.Action,
            ResourceType = row.ResourceType,
            ResourceId = row.ResourceId,
            ActorUserId = row.ActorUserId,
            ActorType = row.ActorType,
            ActorRef = row.ActorRef,
            ImpersonatorRef = row.ImpersonatorRef,
            Channel = row.Channel,
            RequestId = row.RequestId,
            Category = row.Category,
            ChangesJson = row.ChangesJson,
            ContextJson = row.ContextJson,
            IpAddress = row.IpAddress,
            UserAgent = row.UserAgent,
            Sequence = row.Sequence,
            KeyVersion = row.KeyVersion,
            HashVersion = row.HashVersion,
            PreviousHash = row.PreviousHash,
            RecordHash = row.RecordHash,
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
