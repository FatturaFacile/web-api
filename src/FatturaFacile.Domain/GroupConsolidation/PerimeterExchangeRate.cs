// <copyright file="PerimeterExchangeRate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.GroupConsolidation;

/// <summary>An exchange rate of a perimeter. A rate without a node applies to the currency; a historical rate belongs to one entity.</summary>
public sealed class PerimeterExchangeRate : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the perimeter.</summary>
    public Guid PerimeterId { get; set; }

    /// <summary>Gets or sets the entity of the rate, if any.</summary>
    public Guid? NodeId { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary>Gets or sets the kind of rate.</summary>
    public string RateType { get; set; } = string.Empty;

    /// <summary>Gets or sets the units of presentation currency for one unit of the currency.</summary>
    public decimal Rate { get; set; }

    /// <summary>Gets or sets the date of the rate.</summary>
    public DateOnly? RateDate { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
