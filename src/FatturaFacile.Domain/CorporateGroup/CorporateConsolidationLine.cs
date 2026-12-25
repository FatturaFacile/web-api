// <copyright file="CorporateConsolidationLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CorporateGroup;

/// <summary>An account of the consolidated trial balance (table "consolidation_lines").</summary>
public sealed class CorporateConsolidationLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the run.</summary>
    public Guid RunId { get; set; }

    /// <summary>Gets or sets the account code.</summary>
    public string AccountCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the account name.</summary>
    public string AccountName { get; set; } = string.Empty;

    /// <summary>Gets or sets the account type.</summary>
    public string AccountType { get; set; } = string.Empty;

    /// <summary>Gets or sets the normal balance side.</summary>
    public string NormalBalance { get; set; } = string.Empty;

    /// <summary>Gets or sets the debit of the companies.</summary>
    public decimal AggregatedDebit { get; set; }

    /// <summary>Gets or sets the credit of the companies.</summary>
    public decimal AggregatedCredit { get; set; }

    /// <summary>Gets or sets the debit of the eliminations.</summary>
    public decimal EliminationDebit { get; set; }

    /// <summary>Gets or sets the credit of the eliminations.</summary>
    public decimal EliminationCredit { get; set; }

    /// <summary>Gets or sets the consolidated debit.</summary>
    public decimal ConsolidatedDebit { get; set; }

    /// <summary>Gets or sets the consolidated credit.</summary>
    public decimal ConsolidatedCredit { get; set; }

    /// <summary>Gets or sets the contribution of each company.</summary>
    public IReadOnlyList<CorporateConsolidationShare> CompanyBreakdown { get; set; } = [];

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
