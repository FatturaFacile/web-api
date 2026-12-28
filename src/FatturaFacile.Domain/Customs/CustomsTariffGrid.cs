// <copyright file="CustomsTariffGrid.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Customs;

/// <summary>The forwarding tariffs of a service ("customs_tariff_grids").</summary>
public sealed class CustomsTariffGrid : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the type of service.</summary>
    public string ServiceType { get; set; } = string.Empty;

    /// <summary>Gets or sets the ISO 4217 currency of the rates.</summary>
    public string Currency { get; set; } = "CHF";

    /// <summary>Gets or sets the first day of validity.</summary>
    public DateOnly? ValidFrom { get; set; }

    /// <summary>Gets or sets the last day of validity.</summary>
    public DateOnly? ValidTo { get; set; }

    /// <summary>Gets or sets a value indicating whether the grid is in use.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
