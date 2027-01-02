// <copyright file="SupplierAsnUnitLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierPortals;

/// <summary>
/// The quantity of a notice line packed in a logistic unit.
/// </summary>
public sealed class SupplierAsnUnitLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets or sets the notice.
    /// </summary>
    public Guid AsnId { get; set; }

    /// <summary>
    /// Gets or sets the logistic unit.
    /// </summary>
    public Guid LogisticUnitId { get; set; }

    /// <summary>
    /// Gets or sets the notice line.
    /// </summary>
    public Guid AsnLineId { get; set; }

    /// <summary>
    /// Gets or sets the packed quantity.
    /// </summary>
    public decimal Quantity { get; set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
