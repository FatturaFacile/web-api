// <copyright file="GelatoShowcaseActiveFlavor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ArtisanalGelato;

/// <summary>
/// An active flavor well in a gelato showcase ("gelato_showcase_active_flavors").
/// </summary>
public sealed class GelatoShowcaseActiveFlavor : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the optional location identifier.</summary>
    public Guid? LocationId { get; set; }

    /// <summary>Gets or sets the showcase location key (e.g. "main").</summary>
    public string LocationKey { get; set; } = "main";

    /// <summary>Gets or sets the 1-based showcase well slot number (1..24).</summary>
    public int SlotNumber { get; set; }

    /// <summary>Gets or sets the assigned balanced recipe identifier.</summary>
    public Guid RecipeId { get; set; }

    /// <summary>Gets or sets a value indicating whether the slot is active.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
