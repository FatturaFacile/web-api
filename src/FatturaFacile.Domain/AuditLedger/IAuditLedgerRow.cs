// <copyright file="IAuditLedgerRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AuditLedger;

/// <summary>
/// The content of a row of the audit ledger, shared by the active ledger and by the archive of the restores, so that one reader,
/// one hasher and one verifier serve both.
/// </summary>
public interface IAuditLedgerRow
{
    /// <summary>Gets the id of the entry.</summary>
    public Guid EntryId { get; }

    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; }

    /// <summary>Gets the company the entry belongs to.</summary>
    public Guid CompanyId { get; }

    /// <summary>Gets the instant of the event (UTC).</summary>
    public DateTime EventTimestamp { get; }

    /// <summary>Gets the module code.</summary>
    public string ModuleCode { get; }

    /// <summary>Gets the action.</summary>
    public string Action { get; }

    /// <summary>Gets the resource type.</summary>
    public string ResourceType { get; }

    /// <summary>Gets the resource id.</summary>
    public string ResourceId { get; }

    /// <summary>Gets the acting user.</summary>
    public Guid? ActorUserId { get; }

    /// <summary>Gets the actor type.</summary>
    public string ActorType { get; }

    /// <summary>Gets the pseudonymous reference of the actor.</summary>
    public string? ActorRef { get; }

    /// <summary>Gets the reference of the user that impersonated the actor.</summary>
    public string? ImpersonatorRef { get; }

    /// <summary>Gets the channel ("web", "desktop", "mobile", "api").</summary>
    public string? Channel { get; }

    /// <summary>Gets the request id.</summary>
    public string? RequestId { get; }

    /// <summary>Gets the category.</summary>
    public string? Category { get; }

    /// <summary>Gets the canonical JSON document of the changes ({"old": {}, "new": {}}).</summary>
    public string? ChangesJson { get; }

    /// <summary>Gets the JSON document of the request context.</summary>
    public string? ContextJson { get; }

    /// <summary>Gets the (truncated) client address.</summary>
    public string? IpAddress { get; }

    /// <summary>Gets the user agent.</summary>
    public string? UserAgent { get; }

    /// <summary>Gets the position of the entry in the chain of its tenant.</summary>
    public long Sequence { get; }

    /// <summary>Gets the version of the key of the chain.</summary>
    public int KeyVersion { get; }

    /// <summary>Gets the version of the hash algorithm (2: keyed HMAC).</summary>
    public int HashVersion { get; }

    /// <summary>Gets the hash of the previous entry.</summary>
    public string PreviousHash { get; }

    /// <summary>Gets the hash of the entry.</summary>
    public string RecordHash { get; }
}
