// <copyright file="ReportingPackage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.GroupConsolidation;

/// <summary>The reporting package (trial balance) of an entity.</summary>
public sealed class ReportingPackage : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the perimeter.</summary>
    public Guid PerimeterId { get; set; }

    /// <summary>Gets or sets the entity.</summary>
    public Guid NodeId { get; set; }

    /// <summary>Gets or sets the origin.</summary>
    public string Source { get; set; } = string.Empty;

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary>Gets or sets the imported file name.</summary>
    public string? FileName { get; set; }

    /// <summary>Gets or sets the number of rows.</summary>
    public int LinesCount { get; set; }

    /// <summary>Gets or sets the total debit.</summary>
    public decimal TotalDebit { get; set; }

    /// <summary>Gets or sets the total credit.</summary>
    public decimal TotalCredit { get; set; }

    /// <summary>Gets or sets a value indicating whether debit equals credit.</summary>
    public bool IsBalanced { get; set; }

    /// <summary>Gets or sets the import instant.</summary>
    public DateTime ImportedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
