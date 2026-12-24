// <copyright file="TaxEngineSettings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.TaxEngine;

/// <summary>The cross-border settings of a company ("tax_engine_company_settings").</summary>
public sealed class TaxEngineSettings : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the fiscal country.</summary>
    public string FiscalCountry { get; set; } = "IT";

    /// <summary>Gets or sets a value indicating whether the company is registered in VIES.</summary>
    public bool ViesActive { get; set; }

    /// <summary>Gets or sets the VAT identification number.</summary>
    public string? VatIdentificationNumber { get; set; }

    /// <summary>Gets or sets a value indicating whether the company opted for the OSS.</summary>
    public bool OssVoluntaryOptIn { get; set; }

    /// <summary>Gets or sets a value indicating whether the company is registered for the IOSS.</summary>
    public bool IossRegistered { get; set; }

    /// <summary>Gets or sets the IOSS number.</summary>
    public string? IossNumber { get; set; }

    /// <summary>Gets or sets a value indicating whether the company opted for the Swiss mail-order regime.</summary>
    public bool ChMailOrderOptIn { get; set; }

    /// <summary>Gets or sets the day of the Swiss mail-order registration.</summary>
    public DateOnly? ChMailOrderRegisteredAt { get; set; }

    /// <summary>Gets or sets the year-to-date EU distance sales in euro.</summary>
    public decimal EuB2cVolumeEurYtd { get; set; }

    /// <summary>Gets or sets the year-to-date Swiss mail-order supplies in francs.</summary>
    public decimal ChMailOrderVolumeChfYtd { get; set; }

    /// <summary>Gets or sets the year of the volumes.</summary>
    public int? VolumeYear { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
