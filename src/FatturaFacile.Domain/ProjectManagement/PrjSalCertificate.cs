// <copyright file="PrjSalCertificate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>A SAL progress certificate (Stato Avanzamento Lavori, Akontorechnung or Teilrechnung) of a billing contract.</summary>
public sealed class PrjSalCertificate : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the company.</summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid ProjectId { get; set; }

    /// <summary>Gets or sets the billing contract.</summary>
    public Guid BillingContractId { get; set; }

    /// <summary>Gets or sets the number of the certificate within the contract.</summary>
    public int SalNumber { get; set; }

    /// <summary>Gets or sets the start of the period.</summary>
    public DateOnly PeriodStartDate { get; set; }

    /// <summary>Gets or sets the end of the period.</summary>
    public DateOnly PeriodEndDate { get; set; }

    /// <summary>Gets or sets the cumulative completion of the previous certificate.</summary>
    public decimal PreviousCompletionPercent { get; set; }

    /// <summary>Gets or sets the cumulative completion of this certificate.</summary>
    public decimal CumulativeCompletionPercent { get; set; }

    /// <summary>Gets or sets the cumulative gross earned value.</summary>
    public decimal CumulativeGrossEarnedValue { get; set; }

    /// <summary>Gets or sets the cumulative gross of the previous certificates.</summary>
    public decimal PreviousSalCumulativeBilled { get; set; }

    /// <summary>Gets or sets the gross amount of the period.</summary>
    public decimal CurrentPeriodGrossSal { get; set; }

    /// <summary>Gets or sets the advance deducted.</summary>
    public decimal AdvanceDeductionAmount { get; set; }

    /// <summary>Gets or sets the guarantee retention withheld on payment.</summary>
    public decimal GuaranteeRetentionWithheld { get; set; }

    /// <summary>Gets or sets the amount invoiced (the VAT base).</summary>
    public decimal InvoiceAmount { get; set; }

    /// <summary>Gets or sets the amount the customer pays now, VAT excluded.</summary>
    public decimal NetBillableAmount { get; set; }

    /// <summary>Gets or sets a value indicating whether this is the final certificate (100%).</summary>
    public bool IsFinal { get; set; }

    /// <summary>Gets or sets the status (see <see cref="PrjBillingVocabulary.OpenSalStatuses"/>).</summary>
    public string Status { get; set; } = PrjBillingVocabulary.SalDraft;

    /// <summary>Gets or sets when the customer approved.</summary>
    public DateTime? CustomerApprovedAt { get; set; }

    /// <summary>Gets or sets who approved on the customer side.</summary>
    public string? CustomerApprovedBy { get; set; }

    /// <summary>Gets or sets the sales invoice.</summary>
    public Guid? SalesInvoiceId { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Assigns the company.</summary>
    /// <param name="companyId">The company.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
