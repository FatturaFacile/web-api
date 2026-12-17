// <copyright file="QmcNcrDetail.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.QualityMaintenance;

/// <summary>The production data of a non-conformity of the quality module (table "qmc_ncr_details").</summary>
public sealed class QmcNcrDetail : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the non-conformity.</summary>
    public Guid NcrId { get; set; }

    /// <summary>Gets or sets the product.</summary>
    public Guid? ProductId { get; set; }

    /// <summary>Gets or sets the lot number.</summary>
    public string? LotNumber { get; set; }

    /// <summary>Gets or sets the affected quantity.</summary>
    public decimal QuantityAffected { get; set; }

    /// <summary>Gets or sets the defective quantity.</summary>
    public decimal QuantityDefective { get; set; }

    /// <summary>Gets or sets the status of the production workflow.</summary>
    public string ExtendedStatus { get; set; } = "open";

    /// <summary>Gets or sets the inspection that raised it.</summary>
    public Guid? InspectionId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
