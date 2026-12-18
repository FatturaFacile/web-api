// <copyright file="PunchImport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>A punch taken from a reader: the pair of reader and external identifier makes an import repeatable.</summary>
public sealed class PunchImport : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the reader that sent the punch.</summary>
    public string ReaderId { get; set; } = string.Empty;

    /// <summary>Gets or sets the identifier of the punch for the reader.</summary>
    public string ExternalId { get; set; } = string.Empty;

    /// <summary>Gets or sets the user of the punch.</summary>
    public Guid? UserId { get; set; }

    /// <summary>Gets or sets the clock event the punch became.</summary>
    public Guid? ClockEventId { get; set; }

    /// <summary>Gets or sets the meal booking the punch became.</summary>
    public Guid? MealBookingId { get; set; }

    /// <summary>Gets or sets the instant of the import, in UTC.</summary>
    public DateTime ImportedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
