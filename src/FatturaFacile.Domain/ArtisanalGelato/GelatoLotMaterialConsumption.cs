// <copyright file="GelatoLotMaterialConsumption.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ArtisanalGelato;

/// <summary>
/// A raw material or parent base lot consumption recorded against a <see cref="GelatoPasteurizationChurnLot"/> ("gelato_lot_material_consumptions").
/// </summary>
public sealed class GelatoLotMaterialConsumption : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the consuming lot identifier.</summary>
    public Guid LotId { get; set; }

    /// <summary>Gets or sets the consumed technical ingredient identifier.</summary>
    public Guid? IngredientId { get; set; }

    /// <summary>Gets or sets the consumed parent base lot identifier.</summary>
    public Guid? SourceLotId { get; set; }

    /// <summary>Gets or sets the raw supplier lot code.</summary>
    public string? RawLotCode { get; set; }

    /// <summary>Gets or sets the consumed weight in grams.</summary>
    public decimal Grams { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
