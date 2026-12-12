// <copyright file="ShipmentTrackingEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// One status the tracking of a shipment went through (table "shipment_tracking_events"), entered by hand or told by the carrier.
/// </summary>
/// <param name="shipmentId">The shipment.</param>
/// <param name="status">The status.</param>
/// <param name="occurredAt">When the status happened (UTC).</param>
/// <param name="source">Where the event comes from ("manual", "system" or "carrier").</param>
public sealed class ShipmentTrackingEvent(Guid shipmentId, string status, DateTime occurredAt, string source) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The event was entered by a user.
    /// </summary>
    public const string ManualSource = "manual";

    /// <summary>
    /// The event was recorded by the application.
    /// </summary>
    public const string SystemSource = "system";

    /// <summary>
    /// The event was told by the carrier.
    /// </summary>
    public const string CarrierSource = "carrier";

    /// <summary>
    /// The maximum length of a description.
    /// </summary>
    public const int DescriptionMaxLength = 255;

    /// <summary>
    /// The maximum length of a location.
    /// </summary>
    public const int LocationMaxLength = 150;

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the shipment.
    /// </summary>
    public Guid ShipmentId { get; } = shipmentId;

    /// <summary>
    /// Gets the status.
    /// </summary>
    public string Status { get; } = status;

    /// <summary>
    /// Gets when the status happened (UTC).
    /// </summary>
    public DateTime OccurredAt { get; } = occurredAt;

    /// <summary>
    /// Gets where the event comes from.
    /// </summary>
    public string Source { get; } = source;

    /// <summary>
    /// Gets the description, if any.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Gets the location, if any.
    /// </summary>
    public string? Location { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the description and the location.
    /// </summary>
    /// <param name="description">The description.</param>
    /// <param name="location">The location.</param>
    public void Describe(string? description, string? location)
    {
        Description = description;
        Location = location;
    }
}
