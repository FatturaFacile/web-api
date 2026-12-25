// <copyright file="CorporateConsolidationElimination.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CorporateGroup;

/// <summary>An intragroup balance removed by a consolidation (table "consolidation_eliminations").</summary>
public sealed class CorporateConsolidationElimination : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the run.</summary>
    public Guid RunId { get; set; }

    /// <summary>Gets or sets the intercompany operation.</summary>
    public Guid IntercompanyTransactionId { get; set; }

    /// <summary>Gets or sets the type.</summary>
    public string EliminationType { get; set; } = string.Empty;

    /// <summary>Gets or sets the account debited.</summary>
    public string DebitAccountCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the account credited.</summary>
    public string CreditAccountCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the amount in the group currency.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
