// <copyright file="RecipientSettlement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.WithholdingRecipients;

/// <summary>One compensation paid to a recipient, with every tax figure frozen at the payment date ("fiscal_recipient_settlements").</summary>
public sealed class RecipientSettlement : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the recipient.</summary>
    public Guid RecipientProfileId { get; set; }

    /// <summary>Gets or sets the INL communication that allowed the payment.</summary>
    public Guid? InlNotificationId { get; set; }

    /// <summary>Gets or sets the regime at posting.</summary>
    public string Regime { get; set; } = string.Empty;

    /// <summary>Gets or sets the jurisdiction at posting.</summary>
    public string Jurisdiction { get; set; } = string.Empty;

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary>Gets or sets the document number.</summary>
    public string? DocumentNumber { get; set; }

    /// <summary>Gets or sets the day of the service.</summary>
    public DateOnly ServiceDate { get; set; }

    /// <summary>Gets or sets the day of the payment.</summary>
    public DateOnly PaymentDate { get; set; }

    /// <summary>Gets or sets the tax year.</summary>
    public int TaxYear { get; set; }

    /// <summary>Gets or sets the month of the payment, "yyyy-MM".</summary>
    public string AccrualMonth { get; set; } = string.Empty;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = RecipientSettlementStatuses.Posted;

    /// <summary>Gets or sets the gross amount.</summary>
    public decimal GrossAmount { get; set; }

    /// <summary>Gets or sets the flat-rate deduction.</summary>
    public decimal FlatRateDeduction { get; set; }

    /// <summary>Gets or sets the taxable base.</summary>
    public decimal TaxableBase { get; set; }

    /// <summary>Gets or sets the withholding rate.</summary>
    public decimal WithholdingRate { get; set; }

    /// <summary>Gets or sets the IRPEF withholding.</summary>
    public decimal IrpefWithholding { get; set; }

    /// <summary>Gets or sets the INPS base.</summary>
    public decimal InpsBase { get; set; }

    /// <summary>Gets or sets the INPS contributions.</summary>
    public decimal InpsTotal { get; set; }

    /// <summary>Gets or sets the worker share of INPS.</summary>
    public decimal InpsWorker { get; set; }

    /// <summary>Gets or sets the company share of INPS.</summary>
    public decimal InpsCompany { get; set; }

    /// <summary>Gets or sets the revenue stamp.</summary>
    public decimal StampDuty { get; set; }

    /// <summary>Gets or sets the Enasarco base.</summary>
    public decimal EnasarcoBase { get; set; }

    /// <summary>Gets or sets the agent share of Enasarco.</summary>
    public decimal EnasarcoAgent { get; set; }

    /// <summary>Gets or sets the company share of Enasarco.</summary>
    public decimal EnasarcoCompany { get; set; }

    /// <summary>Gets or sets the FIRR accrual.</summary>
    public decimal FirrAccrual { get; set; }

    /// <summary>Gets or sets the AVS base.</summary>
    public decimal AvsBase { get; set; }

    /// <summary>Gets or sets the payee share of AVS.</summary>
    public decimal AvsEmployee { get; set; }

    /// <summary>Gets or sets the company share of AVS.</summary>
    public decimal AvsEmployer { get; set; }

    /// <summary>Gets or sets the acquisition expenses.</summary>
    public decimal AcquisitionExpenses { get; set; }

    /// <summary>Gets or sets the Swiss source tax.</summary>
    public decimal SourceTax { get; set; }

    /// <summary>Gets or sets the non-taxable amount.</summary>
    public decimal NonTaxableAmount { get; set; }

    /// <summary>Gets or sets the net payable amount.</summary>
    public decimal NetPayable { get; set; }

    /// <summary>Gets or sets the cost for the company.</summary>
    public decimal CompanyCost { get; set; }

    /// <summary>Gets or sets the code of the non-taxable amount.</summary>
    public string? NonTaxableCode { get; set; }

    /// <summary>Gets or sets the CU causal.</summary>
    public string? CuCausal { get; set; }

    /// <summary>Gets or sets the F24 due date.</summary>
    public DateOnly? F24DueDate { get; set; }

    /// <summary>Gets or sets the F24 lines as JSON.</summary>
    public string? F24Lines { get; set; }

    /// <summary>Gets or sets a value indicating whether a UniEmens flow is due.</summary>
    public bool UniemensRequired { get; set; }

    /// <summary>Gets or sets the payment reference.</summary>
    public string? PaymentReference { get; set; }

    /// <summary>Gets or sets thresholds, notes and effective rate as JSON.</summary>
    public string? Breakdown { get; set; }

    /// <summary>Gets or sets the warning codes as JSON.</summary>
    public string? Warnings { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
