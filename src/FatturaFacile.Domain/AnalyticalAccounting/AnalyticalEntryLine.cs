// <copyright file="AnalyticalEntryLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AnalyticalAccounting;

/// <summary>
/// A line of an analytical entry: a signed amount on the dimensions it is booked on (cost center, profit center, project, product
/// line), with the way each dimension was found. The Laravel table "analytical_entry_lines".
/// </summary>
public sealed class AnalyticalEntryLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the entry.</summary>
    public Guid AnalyticalEntryId { get; set; }

    /// <summary>Gets or sets the position in the entry, from 1.</summary>
    public int LineNumber { get; set; } = 1;

    /// <summary>Gets or sets the cost center.</summary>
    public Guid? CostCenterId { get; set; }

    /// <summary>Gets or sets the profit center.</summary>
    public Guid? ProfitCenterId { get; set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid? ProjectId { get; set; }

    /// <summary>Gets or sets the product line.</summary>
    public Guid? ProductLineId { get; set; }

    /// <summary>Gets or sets the department.</summary>
    public Guid? DepartmentId { get; set; }

    /// <summary>Gets or sets the location.</summary>
    public Guid? LocationId { get; set; }

    /// <summary>Gets or sets the cost element type.</summary>
    public string CostElementType { get; set; } = string.Empty;

    /// <summary>Gets or sets the signed amount, with 4 decimals.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the share of the posting line this line carries, when it comes from an allocation vector.</summary>
    public decimal? SplitPercentage { get; set; }

    /// <summary>Gets or sets the posting date.</summary>
    public DateOnly PostingDate { get; set; }

    /// <summary>Gets or sets the month of the posting date, as "yyyy-MM".</summary>
    public string PeriodKey { get; set; } = string.Empty;

    /// <summary>Gets or sets how the dimensions were found: MANUAL, RULE or MASTER_DEFAULT.</summary>
    public string DerivationSource { get; set; } = "MANUAL";

    /// <summary>Gets or sets the provenance of every dimension and the rules used, as JSON.</summary>
    public string? DerivationMetaJson { get; set; }

    /// <summary>Gets or sets the general ledger journal line the line is correlated with.</summary>
    public Guid? GlJournalLineId { get; set; }

    /// <summary>Gets or sets the invoice line the line is correlated with.</summary>
    public Guid? InvoiceLineId { get; set; }

    /// <summary>Gets or sets the apportionment step that wrote the line.</summary>
    public Guid? ApportionmentStepId { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
