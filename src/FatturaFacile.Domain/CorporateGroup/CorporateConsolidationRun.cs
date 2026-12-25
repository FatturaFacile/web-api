// <copyright file="CorporateConsolidationRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CorporateGroup;

/// <summary>A line-by-line consolidation of companies of the tenant (table "consolidation_runs").</summary>
/// <remarks>Not the general ledger "ConsolidationRun", which consolidates the tenants of a consolidation group.</remarks>
public sealed class CorporateConsolidationRun : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the first day.</summary>
    public DateOnly PeriodStart { get; set; }

    /// <summary>Gets or sets the last day.</summary>
    public DateOnly PeriodEnd { get; set; }

    /// <summary>Gets or sets the currency of the figures.</summary>
    public string GroupCurrency { get; set; } = "EUR";

    /// <summary>Gets or sets the consolidated companies.</summary>
    public IReadOnlyList<Guid> CompanyIds { get; set; } = [];

    /// <summary>Gets or sets the rates into the group currency, by currency.</summary>
    public IReadOnlyDictionary<string, decimal> ExchangeRates { get; set; } = new Dictionary<string, decimal>(StringComparer.Ordinal);

    /// <summary>Gets or sets the consolidated revenue.</summary>
    public decimal TotalRevenue { get; set; }

    /// <summary>Gets or sets the consolidated expenses.</summary>
    public decimal TotalExpenses { get; set; }

    /// <summary>Gets or sets the consolidated assets.</summary>
    public decimal TotalAssets { get; set; }

    /// <summary>Gets or sets the consolidated liabilities.</summary>
    public decimal TotalLiabilities { get; set; }

    /// <summary>Gets or sets the consolidated equity.</summary>
    public decimal TotalEquity { get; set; }

    /// <summary>Gets or sets the number of intercompany operations eliminated.</summary>
    public int EliminatedTransactions { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
