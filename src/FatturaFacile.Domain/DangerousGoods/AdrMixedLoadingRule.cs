// <copyright file="AdrMixedLoadingRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DangerousGoods;

/// <summary>A mixed loading rule between two hazard classes; a row without tenant is global reference data.</summary>
public sealed class AdrMixedLoadingRule : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the first class.</summary>
    public string ClassA { get; set; } = string.Empty;

    /// <summary>Gets or sets the second class.</summary>
    public string ClassB { get; set; } = string.Empty;

    /// <summary>Gets or sets the rule: allowed, prohibited or conditional_segregation.</summary>
    public string Rule { get; set; } = string.Empty;

    /// <summary>Gets or sets the reason code.</summary>
    public string ReasonCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the source: adr_7_5_2, suva_vkf or dlgs_81_08.</summary>
    public string Source { get; set; } = "adr_7_5_2";

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
