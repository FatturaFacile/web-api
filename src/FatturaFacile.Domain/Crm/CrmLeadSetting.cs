// <copyright file="CrmLeadSetting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>How the leads of a company are rated, qualified and deduplicated.</summary>
public sealed class CrmLeadSetting : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the score from which a lead is warm.</summary>
    public int WarmThreshold { get; set; } = 40;

    /// <summary>Gets or sets the score from which a lead is hot.</summary>
    public int HotThreshold { get; set; } = 70;

    /// <summary>Gets or sets the score from which a new lead is qualified (101 never qualifies).</summary>
    public int AutoQualifyThreshold { get; set; } = 80;

    /// <summary>Gets or sets the treatment of repeated submissions: "auto_merge" or "notify".</summary>
    public string DedupMode { get; set; } = "notify";

    /// <summary>Gets or sets the largest edit distance of two company names that are the same.</summary>
    public int DedupLevenshteinMax { get; set; } = 2;

    /// <summary>Gets or sets the smallest similarity of two company names that are the same.</summary>
    public decimal DedupSimilarityMin { get; set; } = 0.85m;

    /// <summary>Gets or sets the country of a lead that names none.</summary>
    public string DefaultCountry { get; set; } = "IT";

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
