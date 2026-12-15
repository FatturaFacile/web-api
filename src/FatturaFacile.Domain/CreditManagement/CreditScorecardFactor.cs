// <copyright file="CreditScorecardFactor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CreditManagement;

/// <summary>A factor of the credit scorecard, the Laravel table "credit_scorecard_factors".</summary>
public sealed class CreditScorecardFactor : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, unique in the company.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the source of the sub-score, one of <see cref="ScorecardFactorSources"/>.</summary>
    public string Source { get; set; } = ScorecardFactorSources.Manual;

    /// <summary>Gets or sets the relative weight.</summary>
    public decimal Weight { get; set; }

    /// <summary>Gets or sets a value indicating whether the factor takes part in the scoring.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets the calculation order.</summary>
    public int SortOrder { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
