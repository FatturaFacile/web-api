// <copyright file="InboxMessage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Outbox;

/// <summary>
/// The proof that one consumer has processed one event. The pair (event, consumer) is unique, which makes a redelivery
/// have no second effect.
/// </summary>
public sealed class InboxMessage : IEntity, ITenantEntity
{
    /// <summary>Gets or sets the identifier of the row.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the owning tenant.</summary>
    public Guid? TenantId { get; set; }

    /// <summary>Gets or sets the processed event.</summary>
    public Guid EventId { get; set; }

    /// <summary>Gets or sets the stable name of the consumer.</summary>
    public string ConsumerName { get; set; } = string.Empty;

    /// <summary>Gets or sets when the event was processed (UTC).</summary>
    public DateTime ProcessedAt { get; set; }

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
