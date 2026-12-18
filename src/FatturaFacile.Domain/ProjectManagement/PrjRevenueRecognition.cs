// <copyright file="PrjRevenueRecognition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>One revenue recognition run of a project for an accounting date: the cumulative revenue and cost of revenue the method recognises and the period adjustments posted to the ledger.</summary>
public sealed class PrjRevenueRecognition : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the company.</summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid ProjectId { get; set; }

    /// <summary>Gets or sets the accounting date.</summary>
    public DateOnly AccountingPeriodDate { get; set; }

    /// <summary>Gets or sets the recognition method of the project.</summary>
    public string? RecognitionMethod { get; set; }

    /// <summary>Gets or sets the contract value.</summary>
    public decimal ContractValue { get; set; }

    /// <summary>Gets or sets the actual cost to date.</summary>
    public decimal CumulativeActualCost { get; set; }

    /// <summary>Gets or sets the estimated total cost (estimate at completion).</summary>
    public decimal EstimatedTotalCostEac { get; set; }

    /// <summary>Gets or sets the completion percentage.</summary>
    public decimal CostCompletionPercentage { get; set; }

    /// <summary>Gets or sets the revenue recognised to date.</summary>
    public decimal CumulativeRecognizedRevenue { get; set; }

    /// <summary>Gets or sets the revenue recognised by this run.</summary>
    public decimal PeriodRevenueAdjustment { get; set; }

    /// <summary>Gets or sets the revenue invoiced to date.</summary>
    public decimal CumulativeBilledRevenue { get; set; }

    /// <summary>Gets or sets the contract asset (recognised less invoiced revenue; negative is a liability).</summary>
    public decimal ContractAssetBalance { get; set; }

    /// <summary>Gets or sets the change of the contract asset in this run.</summary>
    public decimal PeriodContractAssetAdjustment { get; set; }

    /// <summary>Gets or sets the cost of revenue to date.</summary>
    public decimal CumulativeCostOfRevenue { get; set; }

    /// <summary>Gets or sets the cost of revenue released by this run.</summary>
    public decimal PeriodCostOfRevenue { get; set; }

    /// <summary>Gets or sets a value indicating whether the run booked an entry in the ledger.</summary>
    public bool IsPostedToGl { get; set; }

    /// <summary>Gets or sets when the entry was booked.</summary>
    public DateTime? PostedAt { get; set; }

    /// <summary>Gets or sets who ran it.</summary>
    public Guid? RecognizedBy { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Assigns the company.</summary>
    /// <param name="companyId">The company.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
