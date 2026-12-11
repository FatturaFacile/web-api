// <copyright file="ContractSignatureEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ContractAuthoring;

/// <summary>
/// An entry of the audit trail of a signature request (table "contract_signature_events"). Entries are written once and
/// never changed.
/// </summary>
public sealed class ContractSignatureEvent : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The event of a request that was created.</summary>
    public const string CreatedEvent = "created";

    /// <summary>The event of a request that was sent to its provider.</summary>
    public const string SentEvent = "sent";

    /// <summary>The event of a signer who signed.</summary>
    public const string SignedEvent = "signed";

    /// <summary>The event of a request that every signer signed.</summary>
    public const string CompletedEvent = "completed";

    /// <summary>The event of a signer who declined.</summary>
    public const string DeclinedEvent = "declined";

    /// <summary>The event of a request that was cancelled.</summary>
    public const string CancelledEvent = "cancelled";

    /// <summary>The event of a request that passed its expiry day.</summary>
    public const string ExpiredEvent = "expired";

    /// <summary>
    /// Initializes a new instance of the <see cref="ContractSignatureEvent"/> class.
    /// </summary>
    /// <param name="requestId">The signature request.</param>
    /// <param name="signerId">The signer the event is about, or null.</param>
    /// <param name="eventName">The event: created, sent, signed, declined, cancelled or expired.</param>
    /// <param name="actorId">The user who caused the event, or null.</param>
    /// <param name="metadata">Details as JSON, or null.</param>
    public ContractSignatureEvent(Guid requestId, Guid? signerId, string eventName, Guid? actorId, string? metadata)
    {
        RequestId = requestId;
        SignerId = signerId;
        Event = CatalogText.Required(eventName, 40, nameof(eventName));
        ActorId = actorId;
        Metadata = metadata;
    }

    private ContractSignatureEvent()
    {
        Event = string.Empty;
    }

    /// <summary>Gets the company the entry belongs to.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the signature request.</summary>
    public Guid RequestId { get; }

    /// <summary>Gets the signer the event is about, or null.</summary>
    public Guid? SignerId { get; }

    /// <summary>Gets the event name.</summary>
    public string Event { get; }

    /// <summary>Gets the user who caused the event, or null.</summary>
    public Guid? ActorId { get; }

    /// <summary>Gets the details as JSON, or null.</summary>
    public string? Metadata { get; }

    /// <summary>Sets the company of the entry.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
