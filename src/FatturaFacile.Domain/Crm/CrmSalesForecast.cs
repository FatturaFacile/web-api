// <copyright file="CrmSalesForecast.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>The sales expected in a period, for a representative or the whole company.</summary>
public sealed class CrmSalesForecast : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the representative; none means the whole company.</summary>
    public Guid? UserId { get; set; }

    /// <summary>Gets or sets the period ("2027-01" filters by month).</summary>
    public string Period { get; set; } = string.Empty;

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the open amount in the pipeline category.</summary>
    public decimal PipelineAmount { get; set; }

    /// <summary>Gets or sets the best case amount.</summary>
    public decimal BestCaseAmount { get; set; }

    /// <summary>Gets or sets the committed amount.</summary>
    public decimal CommitAmount { get; set; }

    /// <summary>Gets or sets the won amount.</summary>
    public decimal ClosedAmount { get; set; }

    /// <summary>Gets or sets the probability weighted amount.</summary>
    public decimal WeightedAmount { get; set; }

    /// <summary>Gets or sets the quota.</summary>
    public decimal QuotaAmount { get; set; }

    /// <summary>Gets or sets the won amount as a percentage of the quota.</summary>
    public decimal AttainmentPercent { get; set; }

    /// <summary>Gets or sets the state: "draft" or "locked".</summary>
    public string Status { get; set; } = "draft";

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
