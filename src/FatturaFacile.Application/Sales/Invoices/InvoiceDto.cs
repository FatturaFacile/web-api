// <copyright file="InvoiceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// A sales invoice as exposed by the API (Laravel "InvoiceResource"): the stored columns of this API, with decimals as
/// fixed-scale strings, plus the customer summary and the lines when they are loaded. The electronic invoice metadata and
/// the QR-bill data of the Laravel resource belong to the SDI and QR-bill slices and are not part of the resource yet.
/// </summary>
/// <param name="Id">The invoice identifier.</param>
/// <param name="TenantId">The owning tenant.</param>
/// <param name="ContactId">The customer.</param>
/// <param name="InvoiceType">The invoice type.</param>
/// <param name="InvoiceNumber">The number taken from the series.</param>
/// <param name="FiscalYear">The fiscal year of the number.</param>
/// <param name="SequentialNumber">The sequential number inside the series of the year.</param>
/// <param name="Date">The document date.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="Currency">The ISO 4217 currency code.</param>
/// <param name="ExchangeRate">The exchange rate, serialized with six decimals.</param>
/// <param name="ExchangeRateSource">Where the exchange rate comes from.</param>
/// <param name="ExchangeRateDate">The date the exchange rate was frozen on.</param>
/// <param name="PaymentTermId">The payment term of the company.</param>
/// <param name="PaymentMethod">The payment method code.</param>
/// <param name="PaymentTerms">The payment conditions code.</param>
/// <param name="Subtotal">The total of the lines before discounts and taxes.</param>
/// <param name="DiscountAmount">The total discount.</param>
/// <param name="TotalNet">The net total.</param>
/// <param name="TotalTax">The total VAT.</param>
/// <param name="TotalGross">The grand total.</param>
/// <param name="RoundingAmount">The cash rounding.</param>
/// <param name="ReceivableAmount">What the customer owed at issue.</param>
/// <param name="Status">The workflow status.</param>
/// <param name="Locale">The print language.</param>
/// <param name="PaymentStatus">The payment status.</param>
/// <param name="EbillStatus">The status of the electronic invoice.</param>
/// <param name="EbillTransmissionId">The transmission identifier of the electronic invoice.</param>
/// <param name="EbillLastEventAt">The time of the last event of the electronic invoice.</param>
/// <param name="TotalPaid">What was collected so far.</param>
/// <param name="ProformaId">The proforma the invoice was converted from.</param>
/// <param name="SalesOrderId">The sales order the invoice bills.</param>
/// <param name="DeliveryNoteId">The delivery note the invoice bills.</param>
/// <param name="QuoteId">The quote the invoice was created from.</param>
/// <param name="RelatedInvoiceId">The invoice a credit note credits.</param>
/// <param name="IsDeposit">Whether the invoice is a down-payment invoice.</param>
/// <param name="Jurisdiction">The tax jurisdiction.</param>
/// <param name="SplitPayment">Whether the VAT is paid to the tax office.</param>
/// <param name="PaCig">The CIG of the public administration.</param>
/// <param name="PaCup">The CUP of the public administration.</param>
/// <param name="PaCigExemptionReason">The reason the CIG is exempt.</param>
/// <param name="PaSplitPaymentExemption">The reason the split payment is exempt.</param>
/// <param name="PaReferenceBlock">The type of the order reference block.</param>
/// <param name="PaReferenceId">The identifier of the order reference.</param>
/// <param name="PaReferenceDate">The date of the order reference.</param>
/// <param name="NsoOrderId">The NSO order identifier.</param>
/// <param name="ReverseCharge">Whether the reverse charge applies.</param>
/// <param name="Notes">The notes.</param>
/// <param name="FreeTradeAgreementId">The free trade agreement of the origin declaration.</param>
/// <param name="OriginDeclarationText">The origin declaration.</param>
/// <param name="DutyExemptionEligible">Whether the goods qualify for a duty exemption.</param>
/// <param name="Incoterm">The Incoterm.</param>
/// <param name="IncotermPlace">The place of the Incoterm.</param>
/// <param name="FreightAmount">The main carriage.</param>
/// <param name="InsuranceAmount">The insurance.</param>
/// <param name="PostedAt">The time the invoice was issued.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
/// <param name="Contact">The customer summary, omitted when it is not loaded.</param>
/// <param name="Items">The lines, omitted when they are not loaded.</param>
public sealed record InvoiceDto(
    Guid Id,
    Guid? TenantId,
    Guid ContactId,
    string InvoiceType,
    string InvoiceNumber,
    int? FiscalYear,
    int? SequentialNumber,
    DateOnly Date,
    DateOnly? DueDate,
    string Currency,
    [property: FixedScaleDecimal(6)] decimal ExchangeRate,
    string? ExchangeRateSource,
    DateOnly? ExchangeRateDate,
    Guid? PaymentTermId,
    string? PaymentMethod,
    string? PaymentTerms,
    [property: FixedScaleDecimal(2)] decimal Subtotal,
    [property: FixedScaleDecimal(2)] decimal DiscountAmount,
    [property: FixedScaleDecimal(2)] decimal TotalNet,
    [property: FixedScaleDecimal(2)] decimal TotalTax,
    [property: FixedScaleDecimal(2)] decimal TotalGross,
    [property: FixedScaleDecimal(2)] decimal RoundingAmount,
    [property: FixedScaleDecimal(2)] decimal ReceivableAmount,
    string Status,
    string? Locale,
    string PaymentStatus,
    string? EbillStatus,
    string? EbillTransmissionId,
    DateTime? EbillLastEventAt,
    [property: FixedScaleDecimal(2)] decimal TotalPaid,
    Guid? ProformaId,
    Guid? SalesOrderId,
    Guid? DeliveryNoteId,
    Guid? QuoteId,
    Guid? RelatedInvoiceId,
    bool IsDeposit,
    string Jurisdiction,
    bool SplitPayment,
    string? PaCig,
    string? PaCup,
    string? PaCigExemptionReason,
    string? PaSplitPaymentExemption,
    string? PaReferenceBlock,
    string? PaReferenceId,
    DateOnly? PaReferenceDate,
    string? NsoOrderId,
    bool ReverseCharge,
    string? Notes,
    Guid? FreeTradeAgreementId,
    string? OriginDeclarationText,
    bool DutyExemptionEligible,
    string? Incoterm,
    string? IncotermPlace,
    [property: FixedScaleDecimal(2)] decimal? FreightAmount,
    [property: FixedScaleDecimal(2)] decimal? InsuranceAmount,
    DateTime? PostedAt,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] InvoiceContactDto? Contact = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<InvoiceItemDto>? Items = null)
{
    /// <summary>
    /// Gets the FatturaPA document type of a self-invoice or integration (TD16 to TD29); omitted for a plain sales document.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DocumentType { get; init; }

    /// <summary>
    /// Gets the received supplier invoice a self-invoice was issued from; omitted for a plain sales document.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Guid? SourcePassiveInvoiceId { get; init; }

    /// <summary>
    /// Gets what the customer has to pay (gross less ENASARCO and split payment VAT).
    /// </summary>
    [FixedScaleDecimal(2)]
    public decimal AmountDue { get; init; }

    /// <summary>
    /// Gets a value indicating whether the virtual stamp duty applies.
    /// </summary>
    public bool StampDutyApplied { get; init; }

    /// <summary>
    /// Gets a value indicating whether the stamp duty is charged to the customer.
    /// </summary>
    public bool StampDutyCharged { get; init; }

    /// <summary>
    /// Gets the virtual stamp duty.
    /// </summary>
    [FixedScaleDecimal(2)]
    public decimal? StampDutyAmount { get; init; }

    /// <summary>
    /// Gets a value indicating whether the ENASARCO contribution is withheld.
    /// </summary>
    public bool EnasarcoEnabled { get; init; }

    /// <summary>
    /// Gets the ENASARCO mandate type of the agent.
    /// </summary>
    public string? EnasarcoAgentType { get; init; }

    /// <summary>
    /// Gets the commissions subject to ENASARCO.
    /// </summary>
    [FixedScaleDecimal(2)]
    public decimal? EnasarcoBase { get; init; }

    /// <summary>
    /// Gets the share of the commissions withheld, as a percentage.
    /// </summary>
    [FixedScaleDecimal(2)]
    public decimal? EnasarcoPercent { get; init; }

    /// <summary>
    /// Gets the ENASARCO contribution withheld.
    /// </summary>
    [FixedScaleDecimal(2)]
    public decimal EnasarcoAmount { get; init; }

    /// <summary>
    /// Gets the VAT nature code stated for the document; omitted when there is none.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? VatNature { get; init; }

    /// <summary>
    /// Gets the declaration of intent that covers the invoice.
    /// </summary>
    public Guid? DeclarationOfIntentId { get; init; }

    /// <summary>
    /// Gets the name of the bank the customer pays to.
    /// </summary>
    public string? BankName { get; init; }

    /// <summary>
    /// Gets the IBAN the customer pays to.
    /// </summary>
    public string? BankIban { get; init; }
}
