// <copyright file="ExpensePolicyRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ExpenseManagement;

/// <summary>A limit of an expense policy.</summary>
public sealed class ExpensePolicyRule : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the policy.</summary>
    public Guid PolicyId { get; set; }

    /// <summary>Gets or sets the category the rule applies to; null for every category.</summary>
    public string? CategoryCode { get; set; }

    /// <summary>Gets or sets the kind of limit (see <see cref="ExpensePolicyRuleTypes"/>).</summary>
    public string RuleType { get; set; } = ExpensePolicyRuleTypes.MaxPerItem;

    /// <summary>Gets or sets the limit.</summary>
    public decimal LimitAmount { get; set; }

    /// <summary>Gets or sets the severity of a violation (see <see cref="ExpenseSeverities"/>).</summary>
    public string Severity { get; set; } = ExpenseSeverities.Warning;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
