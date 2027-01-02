// <copyright file="AssociationStatementMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>Which ledger account feeds a line of a third-sector statement ("assoc_statement_mappings").</summary>
public sealed class AssociationStatementMapping : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the scheme: A balance sheet, B management report, D cash report.</summary>
    public string Scheme { get; set; } = string.Empty;

    /// <summary>Gets or sets the line code of the decree.</summary>
    public string LineCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the ledger account.</summary>
    public Guid AccountId { get; set; }

    /// <summary>Gets or sets the cost centre the mapping is limited to.</summary>
    public Guid? CostCenterId { get; set; }

    /// <summary>Gets or sets a value indicating whether the revenue is commercial.</summary>
    public bool IsCommercial { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
