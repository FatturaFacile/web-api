// <copyright file="AnalyticalDerivationRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AnalyticalAccounting;

/// <summary>
/// A prioritized rule that derives the analytical dimensions of a general ledger posting: the match criteria (cause, journal type,
/// product, account, counterparty) and the target dimensions (centers, project, product line, cost element). The Laravel table
/// "analytical_derivation_rules".
/// </summary>
public sealed class AnalyticalDerivationRule : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the priority; the lowest number is tried first.</summary>
    public int Priority { get; set; } = 100;

    /// <summary>Gets or sets a value indicating whether the rule is applied.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets the first day the rule applies.</summary>
    public DateOnly? ValidFrom { get; set; }

    /// <summary>Gets or sets the last day the rule applies.</summary>
    public DateOnly? ValidTo { get; set; }

    /// <summary>Gets or sets the accounting cause to match.</summary>
    public Guid? AccountingCauseId { get; set; }

    /// <summary>Gets or sets the journal type to match.</summary>
    public string? JournalType { get; set; }

    /// <summary>Gets or sets the product to match.</summary>
    public Guid? ProductId { get; set; }

    /// <summary>Gets or sets the product category to match.</summary>
    public Guid? ProductCategoryId { get; set; }

    /// <summary>Gets or sets the account to match.</summary>
    public Guid? AccountId { get; set; }

    /// <summary>Gets or sets the counterparty type to match: customer, supplier or employee.</summary>
    public string? CounterpartyType { get; set; }

    /// <summary>Gets or sets the counterparty to match.</summary>
    public Guid? CounterpartyId { get; set; }

    /// <summary>Gets or sets the cost center the rule derives.</summary>
    public Guid? CostCenterId { get; set; }

    /// <summary>Gets or sets the profit center the rule derives.</summary>
    public Guid? ProfitCenterId { get; set; }

    /// <summary>Gets or sets the project the rule derives.</summary>
    public Guid? ProjectId { get; set; }

    /// <summary>Gets or sets the product line the rule derives.</summary>
    public Guid? ProductLineId { get; set; }

    /// <summary>Gets or sets the cost element type the rule derives.</summary>
    public string? CostElementType { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
