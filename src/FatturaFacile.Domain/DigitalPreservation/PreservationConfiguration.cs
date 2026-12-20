// <copyright file="PreservationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DigitalPreservation;

/// <summary>The digital preservation configuration of a company: regime, conservator, officer, time stamp authority and sealing rules.</summary>
public sealed class PreservationConfiguration : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the regime, one of <see cref="PreservationJurisdictionModes"/>.</summary>
    public string Jurisdiction { get; set; } = PreservationJurisdictionModes.Italy;

    /// <summary>Gets or sets the conservator, one of <see cref="PreservationProviders"/>.</summary>
    public string Provider { get; set; } = PreservationProviders.Local;

    /// <summary>Gets or sets the protected credentials of the conservator, as a JSON object.</summary>
    public string? Credentials { get; set; }

    /// <summary>Gets or sets the name of the preservation officer.</summary>
    public string? PreservationOfficerName { get; set; }

    /// <summary>Gets or sets the tax code of the preservation officer.</summary>
    public string? PreservationOfficerTaxCode { get; set; }

    /// <summary>Gets or sets the address of the time stamp authority.</summary>
    public string? TsaUrl { get; set; }

    /// <summary>Gets or sets the protected credentials of the time stamp authority, as a JSON object.</summary>
    public string? TsaCredentials { get; set; }

    /// <summary>Gets or sets how often the batches are sealed, one of <see cref="PreservationAutoSealFrequencies"/>.</summary>
    public string AutoSealFrequency { get; set; } = PreservationAutoSealFrequencies.Manual;

    /// <summary>Gets or sets the years a batch is kept by default.</summary>
    public int DefaultRetentionYears { get; set; } = 10;

    /// <summary>Gets or sets a value indicating whether the digital preservation is active.</summary>
    public bool IsActive { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
