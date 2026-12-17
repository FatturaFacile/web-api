// <copyright file="BudgetSpendRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Budgeting;

/// <summary>How a document that takes the spend past the threshold of its budget is treated; the most specific rule wins.</summary>
public sealed class BudgetSpendRule : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the account the rule is limited to.</summary>
    public Guid? AccountId { get; set; }

    /// <summary>Gets or sets the cost center the rule is limited to.</summary>
    public Guid? CostCenterId { get; set; }

    /// <summary>Gets or sets the project the rule is limited to.</summary>
    public Guid? ProjectId { get; set; }

    /// <summary>Gets or sets the mode (see <see cref="BudgetSpendModes"/>).</summary>
    public string Mode { get; set; } = BudgetSpendModes.Warning;

    /// <summary>Gets or sets the percentage of the budget that may be spent.</summary>
    public decimal ThresholdPercent { get; set; } = 100m;

    /// <summary>Gets or sets the document types, comma separated.</summary>
    public string DocumentTypes { get; set; } = string.Empty;

    /// <summary>Gets or sets the stages, comma separated.</summary>
    public string Stages { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether a scope without budget is controlled too.</summary>
    public bool EnforceWithoutBudget { get; set; }

    /// <summary>Gets or sets the priority among rules of the same specificity.</summary>
    public int Priority { get; set; }

    /// <summary>Gets or sets a value indicating whether the rule applies.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
