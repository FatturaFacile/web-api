// <copyright file="SalesMarginFact.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Controlling;

/// <summary>A sales margin fact of a sold line (Laravel "bi_sales_margin_facts").</summary>
public sealed class SalesMarginFact : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the posting date.</summary>
    public DateOnly PostingDate { get; set; }

    /// <summary>Gets or sets the fiscal year.</summary>
    public int FiscalYear { get; set; }

    /// <summary>Gets or sets the fiscal month.</summary>
    public int FiscalMonth { get; set; }

    /// <summary>Gets or sets the type of the document.</summary>
    public string DocumentType { get; set; } = "invoice";

    /// <summary>Gets or sets the source document.</summary>
    public Guid? SourceId { get; set; }

    /// <summary>Gets or sets the product.</summary>
    public Guid? ProductId { get; set; }

    /// <summary>Gets or sets the product family.</summary>
    public Guid? ProductFamilyId { get; set; }

    /// <summary>Gets or sets the customer.</summary>
    public Guid? CustomerId { get; set; }

    /// <summary>Gets or sets the country.</summary>
    public string? CountryCode { get; set; }

    /// <summary>Gets or sets the region.</summary>
    public string? RegionCode { get; set; }

    /// <summary>Gets or sets the province.</summary>
    public string? ProvinceCode { get; set; }

    /// <summary>Gets or sets the sales agent.</summary>
    public Guid? SalesAgentId { get; set; }

    /// <summary>Gets or sets the production department.</summary>
    public Guid? ProductionDepartmentId { get; set; }

    /// <summary>Gets or sets the cost center.</summary>
    public Guid? CostCenterId { get; set; }

    /// <summary>Gets or sets the job.</summary>
    public Guid? JobId { get; set; }

    /// <summary>Gets or sets the quantity sold.</summary>
    public decimal QuantitySold { get; set; }

    /// <summary>Gets or sets the gross revenue.</summary>
    public decimal GrossRevenue { get; set; }

    /// <summary>Gets or sets the discount.</summary>
    public decimal DiscountAmount { get; set; }

    /// <summary>Gets or sets the net revenue.</summary>
    public decimal NetRevenue { get; set; }

    /// <summary>Gets or sets the direct cost of goods sold.</summary>
    public decimal DirectCogsAmount { get; set; }

    /// <summary>Gets or sets the allocated overhead.</summary>
    public decimal AllocatedOverheadAmount { get; set; }

    /// <summary>Gets or sets the commission.</summary>
    public decimal CommissionAmount { get; set; }

    /// <summary>Gets or sets the logistics cost.</summary>
    public decimal LogisticsCostAmount { get; set; }

    /// <summary>Gets or sets the first contribution margin.</summary>
    public decimal FirstContributionMargin { get; set; }

    /// <summary>Gets or sets the second contribution margin.</summary>
    public decimal SecondContributionMargin { get; set; }

    /// <summary>Gets or sets the full industrial margin.</summary>
    public decimal FullIndustrialMargin { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
