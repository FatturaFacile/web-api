// <copyright file="ReportingPackageLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.GroupConsolidation;

/// <summary>A row of a reporting package.</summary>
public sealed class ReportingPackageLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the perimeter.</summary>
    public Guid PerimeterId { get; set; }

    /// <summary>Gets or sets the package.</summary>
    public Guid PackageId { get; set; }

    /// <summary>Gets or sets the row number.</summary>
    public int LineNo { get; set; }

    /// <summary>Gets or sets the source account.</summary>
    public string AccountCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the account name.</summary>
    public string AccountName { get; set; } = string.Empty;

    /// <summary>Gets or sets the group account.</summary>
    public string GroupAccountCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the account nature.</summary>
    public string Nature { get; set; } = string.Empty;

    /// <summary>Gets or sets the debit.</summary>
    public decimal Debit { get; set; }

    /// <summary>Gets or sets the credit.</summary>
    public decimal Credit { get; set; }

    /// <summary>Gets or sets the debit minus credit balance.</summary>
    public decimal Balance { get; set; }

    /// <summary>Gets or sets the opening balance.</summary>
    public decimal? OpeningBalance { get; set; }

    /// <summary>Gets or sets the counterparty entity.</summary>
    public Guid? CounterpartyNodeId { get; set; }

    /// <summary>Gets or sets the intercompany tag.</summary>
    public string? IcTag { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
