// <copyright file="PrjBillingContract.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>The billing contract of a project (Mod 081): how the work is invoiced, the advance, the retention and the cap.</summary>
public sealed class PrjBillingContract : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the company.</summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the project; a project has at most one contract.</summary>
    public Guid ProjectId { get; set; }

    /// <summary>Gets or sets the customer, copied from the project.</summary>
    public Guid CustomerId { get; set; }

    /// <summary>Gets or sets the billing model (see <see cref="PrjBillingVocabulary.Models"/>).</summary>
    public string BillingModel { get; set; } = PrjBillingVocabulary.TimeAndMaterials;

    /// <summary>Gets or sets the fiscal jurisdiction: IT or CH.</summary>
    public string FiscalJurisdiction { get; set; } = PrjBillingVocabulary.JurisdictionItaly;

    /// <summary>Gets or sets the billing currency.</summary>
    public string CurrencyCode { get; set; } = "EUR";

    /// <summary>Gets or sets the value of the contract.</summary>
    public decimal ContractTotalValue { get; set; }

    /// <summary>Gets or sets the advance payment as a percentage of the contract value.</summary>
    public decimal AdvancePaymentPercent { get; set; }

    /// <summary>Gets or sets the advance payment as an amount; it wins over the percentage when positive.</summary>
    public decimal AdvancePaymentAmount { get; set; }

    /// <summary>Gets or sets the advance already recouped by the certificates.</summary>
    public decimal AdvanceRecoupedAmount { get; set; }

    /// <summary>Gets or sets the guarantee retention percentage.</summary>
    public decimal RetentionGuaranteePercent { get; set; }

    /// <summary>Gets or sets the retention release rule.</summary>
    public string RetentionReleaseRule { get; set; } = PrjBillingVocabulary.ReleaseManual;

    /// <summary>Gets or sets the end of the warranty, for the release at warranty expiry.</summary>
    public DateOnly? RetentionReleaseDate { get; set; }

    /// <summary>Gets or sets the ceiling of everything billed by time and materials.</summary>
    public decimal? CapAmount { get; set; }

    /// <summary>Gets or sets the markup on recharged costs.</summary>
    public decimal MarkupPercent { get; set; }

    /// <summary>Gets or sets the rate card the hours are billed at.</summary>
    public Guid? RateCardId { get; set; }

    /// <summary>Gets or sets the hours of the prepaid retainer.</summary>
    public decimal PrepaidHoursAllowance { get; set; }

    /// <summary>Gets or sets the amount of the prepaid retainer.</summary>
    public decimal PrepaidAmountAllowance { get; set; }

    /// <summary>Gets or sets the balance percentage that raises the low balance alert.</summary>
    public decimal LowBalanceAlertThresholdPercent { get; set; } = 10m;

    /// <summary>Gets or sets when the low balance alert of the retainer was raised; null until then, and again after a top-up lifts the balance.</summary>
    public DateTime? LowBalanceAlertedAt { get; set; }

    /// <summary>Gets or sets the CIG of a public contract.</summary>
    public string? Cig { get; set; }

    /// <summary>Gets or sets the CUP of a public contract.</summary>
    public string? Cup { get; set; }

    /// <summary>Gets or sets the contract reference printed on the invoices.</summary>
    public string? ContractReference { get; set; }

    /// <summary>Gets or sets the date of the contract.</summary>
    public DateOnly? ContractDate { get; set; }

    /// <summary>Gets or sets the life cycle status.</summary>
    public string BillingStatus { get; set; } = PrjBillingVocabulary.ContractDraft;

    /// <summary>Gets or sets the version read by an update (optimistic concurrency).</summary>
    public int Version { get; set; } = 1;

    /// <summary>Gets a value indicating whether the contract can be billed.</summary>
    public bool IsBillable => string.Equals(BillingStatus, PrjBillingVocabulary.ContractActive, StringComparison.Ordinal);

    /// <summary>Gets the advance of the contract: the stated amount, else the percentage of the contract value.</summary>
    /// <returns>The advance to recoup.</returns>
    public decimal AdvanceTotal() =>
        AdvancePaymentAmount > 0m ? AdvancePaymentAmount : Math.Round(ContractTotalValue * AdvancePaymentPercent / 100m, 4, MidpointRounding.AwayFromZero);

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Assigns the company.</summary>
    /// <param name="companyId">The company.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
