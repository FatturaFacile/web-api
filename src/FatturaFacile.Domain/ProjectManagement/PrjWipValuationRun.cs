// <copyright file="PrjWipValuationRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>
/// A period-end work in progress valuation of a project (OIC 23 / IFRS 15 / Swiss GAAP FER 22). A positive difference is a contract asset
/// (revenue recognised above what was billed); a negative one is a contract liability (billing in excess, deferred revenue).
/// </summary>
public sealed class PrjWipValuationRun : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the company.</summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid ProjectId { get; set; }

    /// <summary>Gets or sets the revenue recognition run behind the valuation.</summary>
    public Guid? RevenueRecognitionId { get; set; }

    /// <summary>Gets or sets the period end.</summary>
    public DateOnly PeriodEndDate { get; set; }

    /// <summary>Gets or sets the valuation method (see <see cref="PrjBillingVocabulary.WipMethods"/>).</summary>
    public string ValuationMethod { get; set; } = PrjBillingVocabulary.WipCostToCost;

    /// <summary>Gets or sets the accounting standard.</summary>
    public string AccountingStandard { get; set; } = string.Empty;

    /// <summary>Gets or sets the actual cost to date.</summary>
    public decimal CumulativeActualCostToDate { get; set; }

    /// <summary>Gets or sets the estimated total cost at completion.</summary>
    public decimal EstimatedTotalCostAtCompletion { get; set; }

    /// <summary>Gets or sets the completion ratio (0 to 1).</summary>
    public decimal CompletionRatio { get; set; }

    /// <summary>Gets or sets the revenue recognised to date.</summary>
    public decimal RecognizedRevenueToDate { get; set; }

    /// <summary>Gets or sets the revenue billed to date.</summary>
    public decimal BilledToDate { get; set; }

    /// <summary>Gets or sets the contract asset (positive) or the contract liability (negative).</summary>
    public decimal WipAssetOrDeferredRevenueDiff { get; set; }

    /// <summary>Gets or sets the provision for the expected loss of an onerous contract.</summary>
    public decimal ExpectedLossProvision { get; set; }

    /// <summary>Gets or sets the ledger entry of the recognition.</summary>
    public Guid? GlJournalEntryId { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = PrjBillingVocabulary.WipPosted;

    /// <summary>Gets or sets who ran the valuation.</summary>
    public Guid? RunBy { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Assigns the company.</summary>
    /// <param name="companyId">The company.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
