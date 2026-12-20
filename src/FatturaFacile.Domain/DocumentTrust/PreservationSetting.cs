// <copyright file="PreservationSetting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DocumentTrust;

/// <summary>The settings of the preservation archive of a company: the years each class of document is kept and the time stamp authority.</summary>
public sealed class PreservationSetting : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the years each class of document is kept, as a JSON object keyed by class.</summary>
    public string? RetentionYearsJson { get; set; }

    /// <summary>Gets or sets when the accountant confirmed the retention years.</summary>
    public DateTime? RetentionConfirmedAt { get; set; }

    /// <summary>Gets or sets who recorded the confirmation of the accountant.</summary>
    public Guid? RetentionConfirmedBy { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets the address of the time stamp authority.</summary>
    public string? TsaUrl { get; set; }

    /// <summary>Gets or sets the protected user name of the time stamp authority.</summary>
    public string? TsaUsername { get; set; }

    /// <summary>Gets or sets the protected password of the time stamp authority.</summary>
    public string? TsaPassword { get; set; }

    /// <summary>Gets or sets the name of the time stamp provider.</summary>
    public string? TsaProviderName { get; set; }

    /// <summary>Gets or sets a value indicating whether the company declares the provider qualified.</summary>
    public bool TsaDeclaredQualified { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
