// <copyright file="ViesUidValidationLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.MultiCountryTaxEngine;

/// <summary>The outcome of a VAT / UID number check, cached for a day ("vies_uid_validation_logs").</summary>
public sealed class ViesUidValidationLog : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the country.</summary>
    public string CountryCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the normalised number.</summary>
    public string VatNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the registry, VIES or UID_CH.</summary>
    public string RegistryType { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the number is accepted.</summary>
    public bool IsValid { get; set; }

    /// <summary>Gets or sets how the number was checked.</summary>
    public string Source { get; set; } = string.Empty;

    /// <summary>Gets or sets when the number was checked.</summary>
    public DateTime ValidatedAt { get; set; }

    /// <summary>Gets or sets until when the outcome is reused.</summary>
    public DateTime ExpiresAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
