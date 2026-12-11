// <copyright file="DownPaymentInstallment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DownPayments;

/// <summary>
/// One installment of the payment plan of a chain (table "down_payment_schedule_installments", Laravel "DownPaymentInstallment"): what
/// to ask the customer for, when, and with which instrument.
/// </summary>
public sealed class DownPaymentInstallment : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DownPaymentInstallment"/> class, planned.
    /// </summary>
    /// <param name="chainId">The chain.</param>
    /// <param name="sequence">The position in the plan, from 1.</param>
    /// <param name="terms">The terms the plan computed.</param>
    public DownPaymentInstallment(Guid chainId, int sequence, InstallmentTerms terms)
    {
        ArgumentNullException.ThrowIfNull(terms);
        ChainId = chainId;
        Sequence = sequence;
        MilestoneLabel = terms.MilestoneLabel;
        TriggerType = terms.TriggerType;
        DueDate = terms.DueDate;
        CalculationMode = terms.CalculationMode;
        Percentage = terms.Percentage;
        AmountNet = terms.AmountNet;
        AmountVat = terms.AmountVat;
        AmountGross = terms.AmountGross;
        InstrumentType = terms.InstrumentType;
        VatBreakdownJson = terms.VatBreakdownJson;
        Status = InstallmentStatuses.Planned;
    }

    /// <summary>Initializes a new instance of the <see cref="DownPaymentInstallment"/> class for the persistence layer.</summary>
    private DownPaymentInstallment()
    {
        MilestoneLabel = string.Empty;
        TriggerType = InstallmentTriggers.CustomDate;
        CalculationMode = CalculationModes.Percentage;
        InstrumentType = InstrumentTypes.AdvanceInvoiceImmediate;
        Status = InstallmentStatuses.Planned;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the chain.</summary>
    public Guid ChainId { get; }

    /// <summary>Gets the position in the plan, from 1.</summary>
    public int Sequence { get; }

    /// <summary>Gets the label of the milestone.</summary>
    public string MilestoneLabel { get; }

    /// <summary>Gets the trigger.</summary>
    public string TriggerType { get; }

    /// <summary>Gets the due date.</summary>
    public DateOnly? DueDate { get; private set; }

    /// <summary>Gets the calculation mode.</summary>
    public string CalculationMode { get; }

    /// <summary>Gets the percentage of the contract.</summary>
    public decimal? Percentage { get; private set; }

    /// <summary>Gets the net amount.</summary>
    public decimal AmountNet { get; }

    /// <summary>Gets the VAT amount.</summary>
    public decimal AmountVat { get; }

    /// <summary>Gets the gross amount.</summary>
    public decimal AmountGross { get; }

    /// <summary>Gets the instrument.</summary>
    public string InstrumentType { get; }

    /// <summary>Gets the status, see <see cref="InstallmentStatuses"/>.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the split over the VAT rates, as JSON.</summary>
    public string? VatBreakdownJson { get; }

    /// <summary>Gets the pro-forma request or deposit receipt the installment produced.</summary>
    public Guid? LinkedDocumentId { get; private set; }

    /// <summary>Gets the advance invoice the installment produced.</summary>
    public Guid? LinkedInvoiceId { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Changes the status.</summary>
    /// <param name="status">The new status.</param>
    public void ChangeStatus(string status)
    {
        ArgumentNullException.ThrowIfNull(status);
        Status = status;
    }

    /// <summary>Records the document and the invoice the installment produced.</summary>
    /// <param name="status">The new status.</param>
    /// <param name="documentId">The pro-forma request or receipt, or <see langword="null"/> to keep it.</param>
    /// <param name="invoiceId">The advance invoice, or <see langword="null"/> to keep it.</param>
    public void Link(string status, Guid? documentId, Guid? invoiceId)
    {
        ArgumentNullException.ThrowIfNull(status);
        Status = status;
        LinkedDocumentId = documentId ?? LinkedDocumentId;
        LinkedInvoiceId = invoiceId ?? LinkedInvoiceId;
    }

    /// <summary>Frees the installment so it can be emitted again.</summary>
    public void Reopen()
    {
        Status = InstallmentStatuses.Planned;
        LinkedDocumentId = null;
        LinkedInvoiceId = null;
    }
}
