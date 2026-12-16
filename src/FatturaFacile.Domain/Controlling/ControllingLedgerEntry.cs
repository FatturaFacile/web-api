// <copyright file="ControllingLedgerEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Controlling;

/// <summary>
/// One posting of the analytical ledger of the controlling module: an amount of a nature (revenue, direct material, ...) on a cost
/// center and/or a job, of a source. The Laravel table "analytical_ledger_entries"; it is not the entry book of the analytical
/// accounting module.
/// </summary>
public sealed class ControllingLedgerEntry : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the posting date.</summary>
    public DateOnly PostingDate { get; set; }

    /// <summary>Gets or sets the fiscal year (the year of the posting date).</summary>
    public int FiscalYear { get; set; }

    /// <summary>Gets or sets the fiscal month (the month of the posting date).</summary>
    public int FiscalMonth { get; set; }

    /// <summary>Gets or sets the source: sales_invoice, credit_note, purchase_invoice, payroll, timesheet, inventory_issue, manual_analytical or overhead_allocation.</summary>
    public string SourceType { get; set; } = "manual_analytical";

    /// <summary>Gets or sets the document the posting comes from.</summary>
    public Guid? SourceId { get; set; }

    /// <summary>Gets or sets the account code.</summary>
    public string? AccountCode { get; set; }

    /// <summary>Gets or sets the nature: revenue, direct_material, direct_labor, variable_overhead, fixed_overhead or opex.</summary>
    public string NatureType { get; set; } = string.Empty;

    /// <summary>Gets or sets the cost center.</summary>
    public Guid? CostCenterId { get; set; }

    /// <summary>Gets or sets the job.</summary>
    public Guid? JobId { get; set; }

    /// <summary>Gets or sets the product.</summary>
    public Guid? ProductId { get; set; }

    /// <summary>Gets or sets the product family.</summary>
    public Guid? ProductFamilyId { get; set; }

    /// <summary>Gets or sets the customer.</summary>
    public Guid? CustomerId { get; set; }

    /// <summary>Gets or sets the sales agent.</summary>
    public Guid? SalesAgentId { get; set; }

    /// <summary>Gets or sets the amount: revenue and cost are both positive, a credit is negative.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the quantity (hours of labor, units sold).</summary>
    public decimal Quantity { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets a value indicating whether the overhead was allocated.</summary>
    public bool IsAllocated { get; set; }

    /// <summary>Gets or sets the overhead allocation run that created the posting.</summary>
    public Guid? AllocationRunId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
