// <copyright file="PrivacyDsrEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// One step in the history of a data subject request (table "privacy_dsr_events").
/// </summary>
/// <param name="requestId">The request.</param>
/// <param name="event">The event name ("received", "started", ...).</param>
public sealed class PrivacyDsrEvent(Guid requestId, string @event) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the event name.
    /// </summary>
    public const int EventMaxLength = 60;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the request.
    /// </summary>
    public Guid RequestId { get; } = requestId;

    /// <summary>
    /// Gets the event name.
    /// </summary>
    public string Event { get; } = CatalogText.Required(@event, EventMaxLength, nameof(@event));

    /// <summary>
    /// Gets the status before the event.
    /// </summary>
    public string? FromStatus { get; private set; }

    /// <summary>
    /// Gets the status after the event.
    /// </summary>
    public string? ToStatus { get; private set; }

    /// <summary>
    /// Gets the user that caused the event.
    /// </summary>
    public Guid? ActorId { get; private set; }

    /// <summary>
    /// Gets the note.
    /// </summary>
    public string? Note { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the status change, the actor and the note.
    /// </summary>
    /// <param name="fromStatus">The status before.</param>
    /// <param name="toStatus">The status after.</param>
    /// <param name="actorId">The acting user.</param>
    /// <param name="note">The note.</param>
    public void Describe(string? fromStatus, string? toStatus, Guid? actorId, string? note)
    {
        FromStatus = fromStatus;
        ToStatus = toStatus;
        ActorId = actorId;
        Note = note;
    }
}
