// <copyright file="WorkflowAuditEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Workflows;

/// <summary>One link of the hash chain of an instance.</summary>
public sealed class WorkflowAuditEntry : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the instance.</summary>
    public Guid WorkflowInstanceId { get; set; }

    /// <summary>Gets or sets the step the event is about.</summary>
    public Guid? WorkflowInstanceStepId { get; set; }

    /// <summary>Gets or sets the position in the chain, from 1.</summary>
    public int Sequence { get; set; }

    /// <summary>Gets or sets the event.</summary>
    public string EventType { get; set; } = string.Empty;

    /// <summary>Gets or sets the event data, as canonical JSON.</summary>
    public string EventPayloadJson { get; set; } = "{}";

    /// <summary>Gets or sets the acting user.</summary>
    public Guid? ActorUserId { get; set; }

    /// <summary>Gets or sets the event time, to the millisecond so that both database providers keep it unchanged.</summary>
    public DateTime OccurredAt { get; set; }

    /// <summary>Gets or sets the hash of the previous link.</summary>
    public string PreviousHash { get; set; } = string.Empty;

    /// <summary>Gets or sets the keyed hash of this link.</summary>
    public string HmacSignature { get; set; } = string.Empty;

    /// <summary>Gets or sets the version of the key that signed the link.</summary>
    public int KeyVersion { get; set; } = 1;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
