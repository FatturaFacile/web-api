// <copyright file="CmmsAssetDetail.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Cmms;

/// <summary>The CMMS data of a managed asset that neither the asset register nor the plant profile hold.</summary>
public sealed class CmmsAssetDetail : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the asset.</summary>
    public Guid AssetId { get; set; }

    /// <summary>Gets or sets the manufacture year.</summary>
    public int? ManufactureYear { get; set; }

    /// <summary>Gets or sets the installation date.</summary>
    public DateOnly? InstallationDate { get; set; }

    /// <summary>Gets or sets where the equipment stands.</summary>
    public string? Location { get; set; }

    /// <summary>Gets or sets the department.</summary>
    public string? Department { get; set; }

    /// <summary>Gets or sets the kind of usage meter.</summary>
    public string? MeterType { get; set; }

    /// <summary>Gets or sets the unit of the usage meter.</summary>
    public string? MeterUnit { get; set; }

    /// <summary>Gets or sets the expected running hours per day.</summary>
    public decimal OperatingHoursPerDay { get; set; } = CmmsVocabulary.DefaultOperatingHoursPerDay;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
