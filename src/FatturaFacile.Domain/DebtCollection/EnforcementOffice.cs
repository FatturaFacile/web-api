// <copyright file="EnforcementOffice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DebtCollection;

/// <summary>A Swiss debt enforcement office (Betreibungsamt) and the postal code range it covers, the Laravel table "dc_enforcement_offices".</summary>
public sealed class EnforcementOffice : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the first postal code of the range it covers.</summary>
    public string? PostalCodeFrom { get; set; }

    /// <summary>Gets or sets the last postal code of the range it covers.</summary>
    public string? PostalCodeTo { get; set; }

    /// <summary>Gets or sets the street address.</summary>
    public string? Address { get; set; }

    /// <summary>Gets or sets the postal code of the office.</summary>
    public string? PostalCode { get; set; }

    /// <summary>Gets or sets the city.</summary>
    public string? City { get; set; }

    /// <summary>Gets or sets the canton (two letters).</summary>
    public string? Canton { get; set; }

    /// <summary>Gets or sets the e-mail address.</summary>
    public string? Email { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
