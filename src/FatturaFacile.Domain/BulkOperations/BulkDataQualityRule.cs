// <copyright file="BulkDataQualityRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.BulkOperations;

/// <summary>The tenant setting of one data quality rule; a rule without a row keeps the catalog default.</summary>
public sealed class BulkDataQualityRule : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the key of the entity.</summary>
    public string EntityType { get; set; } = string.Empty;

    /// <summary>Gets or sets the rule type: normalization, integrity or deduplication.</summary>
    public string RuleType { get; set; } = string.Empty;

    /// <summary>Gets or sets the rule code.</summary>
    public string RuleCode { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the rule runs.</summary>
    public bool IsEnabled { get; set; } = true;

    /// <summary>Gets or sets the severity: error, warning or info.</summary>
    public string Severity { get; set; } = string.Empty;

    /// <summary>Gets or sets the JSON of the rule settings.</summary>
    public string? ConfigJson { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
