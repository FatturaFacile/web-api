// <copyright file="MealBooking.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>A meal booked by or for a user: one per user, local day and kind of meal. A meal is not a time event.</summary>
public sealed class MealBooking : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the user.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the local day of the meal.</summary>
    public DateOnly MealDate { get; set; }

    /// <summary>Gets or sets the kind of meal (lunch, dinner).</summary>
    public string MealType { get; set; } = string.Empty;

    /// <summary>Gets or sets the instant of the booking, in UTC.</summary>
    public DateTime OccurredAt { get; set; }

    /// <summary>Gets or sets where the booking came from, see <see cref="ClockSources"/>.</summary>
    public string Source { get; set; } = ClockSources.Web;

    /// <summary>Gets or sets the note.</summary>
    public string? Note { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
