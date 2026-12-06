// <copyright file="DocumentEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// An entry of the audit timeline of a sales document (table "document_events").
/// </summary>
/// <param name="eventableType">The stored type of the document (for example "App\Models\Quote").</param>
/// <param name="eventableId">The document identifier.</param>
/// <param name="eventName">The event name (for example "created").</param>
/// <param name="userId">The user who caused the event, when any.</param>
/// <param name="payload">The event data as JSON text, when any.</param>
public sealed class DocumentEvent(string eventableType, Guid eventableId, string eventName, Guid? userId, string? payload) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the type and the event name.
    /// </summary>
    public const int NameMaxLength = 255;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the stored type of the document.
    /// </summary>
    public string EventableType { get; } = CatalogText.Required(eventableType, NameMaxLength, nameof(eventableType));

    /// <summary>
    /// Gets the document identifier.
    /// </summary>
    public Guid EventableId { get; } = eventableId;

    /// <summary>
    /// Gets the user who caused the event.
    /// </summary>
    public Guid? UserId { get; } = userId;

    /// <summary>
    /// Gets the event name.
    /// </summary>
    public string EventName { get; } = CatalogText.Required(eventName, NameMaxLength, nameof(eventName));

    /// <summary>
    /// Gets the event data as JSON text.
    /// </summary>
    public string? Payload { get; } = payload;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
