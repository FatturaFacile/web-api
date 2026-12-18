// <copyright file="TimeAuditRecord.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>An entry of the tamper-evident history of the working time records (hash chain, CJEU C-55/18).</summary>
public sealed class TimeAuditRecord : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The record was created.</summary>
    public const string Created = "Created";

    /// <summary>The record was changed.</summary>
    public const string Modified = "Modified";

    /// <summary>The record was replaced by a correction.</summary>
    public const string Amended = "Amended";

    /// <summary>The record was deleted.</summary>
    public const string Deleted = "Deleted";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the user the record belongs to.</summary>
    public Guid? UserId { get; set; }

    /// <summary>Gets or sets the kind of record.</summary>
    public string EntityType { get; set; } = string.Empty;

    /// <summary>Gets or sets the record.</summary>
    public Guid? EntityId { get; set; }

    /// <summary>Gets or sets what happened.</summary>
    public string Action { get; set; } = string.Empty;

    /// <summary>Gets or sets the values before, as JSON.</summary>
    public string? BeforeValues { get; set; }

    /// <summary>Gets or sets the values after, as JSON.</summary>
    public string? AfterValues { get; set; }

    /// <summary>Gets or sets the reason.</summary>
    public string? Reason { get; set; }

    /// <summary>Gets or sets the user who acted.</summary>
    public Guid? ActorId { get; set; }

    /// <summary>Gets or sets the name of the user who acted.</summary>
    public string ActorName { get; set; } = string.Empty;

    /// <summary>Gets or sets the instant, in UTC.</summary>
    public DateTime OccurredAt { get; set; }

    /// <summary>Gets or sets the SHA-256 hash of the canonical content and the previous hash.</summary>
    public string? RecordHash { get; set; }

    /// <summary>Gets or sets the hash of the previous entry of the company.</summary>
    public string? PrevHash { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
