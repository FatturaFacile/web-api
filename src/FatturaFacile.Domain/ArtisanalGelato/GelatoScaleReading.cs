// <copyright file="GelatoScaleReading.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ArtisanalGelato;

/// <summary>
/// A weighing station scale reading ("gelato_scale_readings").
/// </summary>
public sealed class GelatoScaleReading : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the optional production lot identifier.</summary>
    public Guid? LotId { get; set; }

    /// <summary>Gets or sets the optional technical ingredient identifier.</summary>
    public Guid? IngredientId { get; set; }

    /// <summary>Gets or sets the measured weight in grams.</summary>
    public decimal Grams { get; set; }

    /// <summary>Gets or sets the reading source (e.g. "manual").</summary>
    public string Source { get; set; } = "manual";

    /// <summary>Gets or sets the optional scale device identifier.</summary>
    public string? Device { get; set; }

    /// <summary>Gets or sets the UTC timestamp when the reading was taken.</summary>
    public DateTimeOffset ReadAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
