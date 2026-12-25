// <copyright file="RecipientSettlementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>A posted compensation.</summary>
public sealed record RecipientSettlementDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the recipient.</summary>
    public Guid RecipientProfileId { get; init; }

    /// <summary>Gets the name of the recipient.</summary>
    public string? RecipientName { get; init; }

    /// <summary>Gets the regime.</summary>
    public string Regime { get; init; } = string.Empty;

    /// <summary>Gets the jurisdiction.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the document number.</summary>
    public string? DocumentNumber { get; init; }

    /// <summary>Gets the day of the service.</summary>
    public DateOnly ServiceDate { get; init; }

    /// <summary>Gets the day of the payment.</summary>
    public DateOnly PaymentDate { get; init; }

    /// <summary>Gets the tax year.</summary>
    public int TaxYear { get; init; }

    /// <summary>Gets the month of the payment.</summary>
    public string AccrualMonth { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the gross amount.</summary>
    public decimal GrossAmount { get; init; }

    /// <summary>Gets the flat-rate deduction.</summary>
    public decimal FlatRateDeduction { get; init; }

    /// <summary>Gets the taxable base.</summary>
    public decimal TaxableBase { get; init; }

    /// <summary>Gets the withholding rate.</summary>
    public decimal WithholdingRate { get; init; }

    /// <summary>Gets the IRPEF withholding.</summary>
    public decimal IrpefWithholding { get; init; }

    /// <summary>Gets the INPS base.</summary>
    public decimal InpsBase { get; init; }

    /// <summary>Gets the INPS contributions.</summary>
    public decimal InpsTotal { get; init; }

    /// <summary>Gets the worker share of INPS.</summary>
    public decimal InpsWorker { get; init; }

    /// <summary>Gets the company share of INPS.</summary>
    public decimal InpsCompany { get; init; }

    /// <summary>Gets the revenue stamp.</summary>
    public decimal StampDuty { get; init; }

    /// <summary>Gets the Enasarco base.</summary>
    public decimal EnasarcoBase { get; init; }

    /// <summary>Gets the agent share of Enasarco.</summary>
    public decimal EnasarcoAgent { get; init; }

    /// <summary>Gets the company share of Enasarco.</summary>
    public decimal EnasarcoCompany { get; init; }

    /// <summary>Gets the FIRR accrual.</summary>
    public decimal FirrAccrual { get; init; }

    /// <summary>Gets the AVS base.</summary>
    public decimal AvsBase { get; init; }

    /// <summary>Gets the payee share of AVS.</summary>
    public decimal AvsEmployee { get; init; }

    /// <summary>Gets the company share of AVS.</summary>
    public decimal AvsEmployer { get; init; }

    /// <summary>Gets the acquisition expenses.</summary>
    public decimal AcquisitionExpenses { get; init; }

    /// <summary>Gets the source tax.</summary>
    public decimal SourceTax { get; init; }

    /// <summary>Gets the non-taxable amount.</summary>
    public decimal NonTaxableAmount { get; init; }

    /// <summary>Gets the net payable amount.</summary>
    public decimal NetPayable { get; init; }

    /// <summary>Gets the cost for the company.</summary>
    public decimal CompanyCost { get; init; }

    /// <summary>Gets the code of the non-taxable amount.</summary>
    public string? NonTaxableCode { get; init; }

    /// <summary>Gets the CU causal.</summary>
    public string? CuCausal { get; init; }

    /// <summary>Gets the F24 due date.</summary>
    public DateOnly? F24DueDate { get; init; }

    /// <summary>Gets the F24 lines.</summary>
    public IReadOnlyList<RecipientF24LineDto> F24Lines { get; init; } = [];

    /// <summary>Gets a value indicating whether a UniEmens flow is due.</summary>
    public bool UniemensRequired { get; init; }

    /// <summary>Gets the INL communication.</summary>
    public Guid? InlNotificationId { get; init; }

    /// <summary>Gets the payment reference.</summary>
    public string? PaymentReference { get; init; }

    /// <summary>Gets the thresholds, notes and effective rate.</summary>
    public RecipientSettlementBreakdownDto? Breakdown { get; init; }

    /// <summary>Gets the warning codes.</summary>
    public IReadOnlyList<string> Warnings { get; init; } = [];

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
