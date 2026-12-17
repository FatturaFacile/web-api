// <copyright file="PrjFinancialSummary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>The financial figures of a project (table "prj_financial_summaries").</summary>
public sealed class PrjFinancialSummary : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid ProjectId { get; set; }

    /// <summary>Gets or sets the contract value.</summary>
    public decimal TotalContractRevenue { get; set; }

    /// <summary>Gets or sets the invoiced revenue.</summary>
    public decimal TotalInvoicedRevenue { get; set; }

    /// <summary>Gets or sets the recognised revenue.</summary>
    public decimal TotalRecognizedRevenue { get; set; }

    /// <summary>Gets or sets the material cost.</summary>
    public decimal ActualMaterialCost { get; set; }

    /// <summary>Gets or sets the labour cost.</summary>
    public decimal ActualLabourCost { get; set; }

    /// <summary>Gets or sets the supplier cost.</summary>
    public decimal ActualSupplierCost { get; set; }

    /// <summary>Gets or sets the fleet and equipment cost.</summary>
    public decimal ActualFleetCost { get; set; }

    /// <summary>Gets or sets the expense cost.</summary>
    public decimal ActualExpenseCost { get; set; }

    /// <summary>Gets or sets the actual cost.</summary>
    public decimal TotalActualCost { get; set; }

    /// <summary>Gets or sets the open purchase commitments.</summary>
    public decimal CommittedPoCost { get; set; }

    /// <summary>Gets or sets the gross profit.</summary>
    public decimal GrossProfitAmount { get; set; }

    /// <summary>Gets or sets the gross profit percentage.</summary>
    public decimal GrossProfitPercentage { get; set; }

    /// <summary>Gets or sets the planned value.</summary>
    public decimal PlannedValue { get; set; }

    /// <summary>Gets or sets the earned value.</summary>
    public decimal EarnedValue { get; set; }

    /// <summary>Gets or sets the budget at completion.</summary>
    public decimal BudgetAtCompletion { get; set; }

    /// <summary>Gets or sets the cost performance index.</summary>
    public decimal CostPerformanceIndex { get; set; } = 1m;

    /// <summary>Gets or sets the schedule performance index.</summary>
    public decimal SchedulePerformanceIndex { get; set; } = 1m;

    /// <summary>Gets or sets the estimate at completion.</summary>
    public decimal EstimateAtCompletion { get; set; }

    /// <summary>Gets or sets the estimate to complete.</summary>
    public decimal EstimateToComplete { get; set; }

    /// <summary>Gets or sets the variance at completion.</summary>
    public decimal VarianceAtCompletion { get; set; }

    /// <summary>Gets or sets when the figures were computed.</summary>
    public DateTime LastRecalculatedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
