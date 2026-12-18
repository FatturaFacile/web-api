// <copyright file="ClockEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>
/// A clock event of a user. The record is append-only: a correction voids the original and links the replacement, a
/// deletion voids the event with who did it and why, and nothing is removed from the database.
/// </summary>
public sealed class ClockEvent : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the user the event belongs to; it carries no foreign key so the record outlives the account.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the instant of the event, in UTC.</summary>
    public DateTime OccurredAt { get; set; }

    /// <summary>Gets or sets the kind, one of <see cref="ClockEventTypes"/>.</summary>
    public string EventType { get; set; } = ClockEventTypes.In;

    /// <summary>Gets or sets the source, one of <see cref="ClockSources"/>.</summary>
    public string Source { get; set; } = ClockSources.Web;

    /// <summary>Gets or sets the note.</summary>
    public string? Note { get; set; }

    /// <summary>Gets or sets the latitude, stored only with the consent of the employee.</summary>
    public decimal? GpsLat { get; set; }

    /// <summary>Gets or sets the longitude, stored only with the consent of the employee.</summary>
    public decimal? GpsLng { get; set; }

    /// <summary>Gets or sets the instant the geolocation consent was in force.</summary>
    public DateTime? GeolocationConsentAt { get; set; }

    /// <summary>Gets or sets the event this one replaces.</summary>
    public Guid? AmendedFromId { get; set; }

    /// <summary>Gets or sets the pseudonymous identifier of the device.</summary>
    public string? SourceDevice { get; set; }

    /// <summary>Gets or sets the work location, one of <see cref="WorkLocations"/>.</summary>
    public string? WorkLocation { get; set; }

    /// <summary>Gets or sets the note on the work location.</summary>
    public string? WorkLocationNote { get; set; }

    /// <summary>Gets or sets the instant the event was voided, in UTC.</summary>
    public DateTime? VoidedAt { get; set; }

    /// <summary>Gets or sets the user who voided the event.</summary>
    public Guid? VoidedByUserId { get; set; }

    /// <summary>Gets or sets why the event was voided ("amended" for a correction).</summary>
    public string? VoidReason { get; set; }

    /// <summary>Gets a value indicating whether the event was voided.</summary>
    public bool IsVoided => VoidedAt is not null;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
