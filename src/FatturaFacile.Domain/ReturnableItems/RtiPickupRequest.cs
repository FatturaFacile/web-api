// <copyright file="RtiPickupRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ReturnableItems;

/// <summary>A request to collect empty containers.</summary>
public sealed class RtiPickupRequest : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the request number.</summary>
    public string RequestNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the counterparty type.</summary>
    public string CounterpartyType { get; set; } = RtiVocabulary.Customer;

    /// <summary>Gets or sets the counterparty id.</summary>
    public Guid CounterpartyId { get; set; }

    /// <summary>Gets or sets the requested pickup date.</summary>
    public DateOnly RequestedPickupDate { get; set; }

    /// <summary>Gets or sets the preferred time window.</summary>
    public string? PreferredTimeWindow { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = RtiVocabulary.Pending;

    /// <summary>Gets or sets the items json.</summary>
    public string ItemsJson { get; set; } = "[]";

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets the route reference.</summary>
    public string? RouteReference { get; set; }

    /// <summary>Gets or sets the scheduled for.</summary>
    public DateOnly? ScheduledFor { get; set; }

    /// <summary>Gets or sets the completed at.</summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>Gets or sets the requested via.</summary>
    public string RequestedVia { get; set; } = "internal";

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
