// <copyright file="Invoice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// A sales invoice, credit note or proforma (table "invoices"). The number comes from the gapless series of its type and
/// year, the totals are computed from the lines, and the status follows <see cref="InvoiceStatuses.Machine"/>. Creating a
/// document issues it, except for a proforma. The emission derives the virtual stamp duty and the ENASARCO contribution of
/// an Italian document; withholding tax, pension fund and public administration data are not written yet.
/// </summary>
/// <param name="contactId">The customer contact.</param>
/// <param name="invoiceNumber">The number taken from the series of the invoice type.</param>
/// <param name="invoiceType">The invoice type (see <see cref="InvoiceTypes"/>).</param>
/// <param name="date">The document date.</param>
/// <param name="currency">The ISO 4217 currency code (three characters).</param>
public sealed class Invoice(Guid contactId, string invoiceNumber, string invoiceType, DateOnly date, string currency) : BaseEnterpriseEntity, ITenantEntity, IBranchDocument
{
    /// <summary>
    /// The code of an invalid status change.
    /// </summary>
    public const string InvalidStatusTransitionCode = "invalid_invoice_status_transition";

    /// <summary>
    /// The maximum length of the short text columns.
    /// </summary>
    public const int ShortTextMaxLength = 255;

    /// <summary>
    /// The maximum length of the notes a request may send.
    /// </summary>
    public const int NotesMaxLength = 2000;

    /// <summary>
    /// The maximum length of the incoterm place.
    /// </summary>
    public const int IncotermPlaceMaxLength = 100;

    /// <summary>
    /// The maximum length of the IBAN.
    /// </summary>
    public const int BankIbanMaxLength = 34;

    /// <summary>
    /// The maximum length of the payment reference of the QR-bill.
    /// </summary>
    public const int QrReferenceMaxLength = 27;

    /// <summary>
    /// The prefix of the provisional number of a draft (Laravel "DRAFT_PREFIX").
    /// </summary>
    public const string DraftNumberPrefix = "DRAFT-";

    /// <summary>
    /// The Italian jurisdiction.
    /// </summary>
    public const string JurisdictionItaly = "IT";

    /// <summary>
    /// The Swiss jurisdiction.
    /// </summary>
    public const string JurisdictionSwitzerland = "CH";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the customer contact.
    /// </summary>
    public Guid ContactId { get; } = contactId;

    /// <inheritdoc/>
    public Guid? BranchId { get; private set; }

    /// <summary>
    /// Gets the part of the net total charged for the transport zone (Mod 185).
    /// </summary>
    public decimal TransportSurchargeAmount { get; private set; }

    /// <summary>
    /// Gets the invoice type (see <see cref="InvoiceTypes"/>).
    /// </summary>
    public string InvoiceType { get; } = RequireType(invoiceType);

    /// <summary>
    /// Gets the number taken from the series of the invoice type.
    /// </summary>
    public string InvoiceNumber { get; private set; } = CatalogText.Required(invoiceNumber, ShortTextMaxLength, nameof(invoiceNumber));

    /// <summary>
    /// Gets the fiscal year of the number.
    /// </summary>
    public int? FiscalYear { get; private set; }

    /// <summary>
    /// Gets the sequential number inside the series of the year.
    /// </summary>
    public int? SequentialNumber { get; private set; }

    /// <summary>
    /// Gets the document date.
    /// </summary>
    public DateOnly Date { get; } = date;

    /// <summary>
    /// Gets the due date, when any.
    /// </summary>
    public DateOnly? DueDate { get; private set; }

    /// <summary>
    /// Gets the ISO 4217 currency code.
    /// </summary>
    public string Currency { get; } = NormalizeCurrency(currency);

    /// <summary>
    /// Gets the units of the accounting currency for one unit of the document currency.
    /// </summary>
    public decimal ExchangeRate { get; private set; } = 1m;

    /// <summary>
    /// Gets where the exchange rate comes from ("document" when the request stated it).
    /// </summary>
    public string? ExchangeRateSource { get; private set; }

    /// <summary>
    /// Gets the date of the rate that was frozen at issue (the document date, or the day of the latest earlier rate).
    /// </summary>
    public DateOnly? ExchangeRateDate { get; private set; }

    /// <summary>
    /// Gets the declaration of intent that covers the invoice: issuing it consumes the ceiling of the declaration.
    /// </summary>
    public Guid? DeclarationOfIntentId { get; private set; }

    /// <summary>
    /// Gets the total of the lines before discounts and taxes.
    /// </summary>
    public decimal Subtotal { get; private set; }

    /// <summary>
    /// Gets the total line discount.
    /// </summary>
    public decimal DiscountAmount { get; private set; }

    /// <summary>
    /// Gets the net total after discounts.
    /// </summary>
    public decimal TotalNet { get; private set; }

    /// <summary>
    /// Gets the total VAT.
    /// </summary>
    public decimal TotalTax { get; private set; }

    /// <summary>
    /// Gets the grand total including VAT.
    /// </summary>
    public decimal TotalGross { get; private set; }

    /// <summary>
    /// Gets the cash rounding of the total (owned by the emission rules of the invoicing slice, not ported yet).
    /// </summary>
    public decimal RoundingAmount { get; }

    /// <summary>
    /// Gets what the customer still owes at issue: the amount due of the document.
    /// </summary>
    public decimal ReceivableAmount { get; private set; }

    /// <summary>
    /// Gets what was collected so far.
    /// </summary>
    public decimal TotalPaid { get; private set; }

    /// <summary>
    /// Gets the payment status (see <see cref="InvoiceStatuses.Unpaid"/>).
    /// </summary>
    public string PaymentStatus { get; private set; } = InvoiceStatuses.Unpaid;

    /// <summary>
    /// Gets the workflow status (see <see cref="InvoiceStatuses"/>).
    /// </summary>
    public string Status { get; private set; } = InvoiceStatuses.Draft;

    /// <summary>
    /// Gets the tax jurisdiction ("IT" or "CH").
    /// </summary>
    public string Jurisdiction { get; private set; } = JurisdictionItaly;

    /// <summary>
    /// Gets a value indicating whether the VAT is paid by the customer to the tax office (split payment).
    /// </summary>
    public bool SplitPayment { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the reverse charge applies.
    /// </summary>
    public bool ReverseCharge { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the invoice is a down-payment invoice.
    /// </summary>
    public bool IsDeposit { get; private set; }

    /// <summary>
    /// Gets the payment term of the company stated on the invoice.
    /// </summary>
    public Guid? PaymentTermId { get; private set; }

    /// <summary>
    /// Gets the payment method (a code of the electronic invoice).
    /// </summary>
    public string? PaymentMethod { get; private set; }

    /// <summary>
    /// Gets the payment conditions (a code of the electronic invoice).
    /// </summary>
    public string? PaymentTerms { get; private set; }

    /// <summary>
    /// Gets the name of the bank the customer pays to.
    /// </summary>
    public string? BankName { get; private set; }

    /// <summary>
    /// Gets the IBAN the customer pays to.
    /// </summary>
    public string? BankIban { get; private set; }

    /// <summary>
    /// Gets the notes shown on the document.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets the print language frozen on the document.
    /// </summary>
    public string? Locale { get; private set; }

    /// <summary>
    /// Gets the proforma this invoice was converted from.
    /// </summary>
    public Guid? ProformaId { get; private set; }

    /// <summary>
    /// Gets the sales order the invoice bills.
    /// </summary>
    public Guid? SalesOrderId { get; private set; }

    /// <summary>
    /// Gets the sales agent the invoice carries (a sales representative, or the user of one; owned by the commissions slice,
    /// read when commissions accrue and never written by the invoice features).
    /// </summary>
    public Guid? SalesRepId { get; }

    /// <summary>
    /// Gets the delivery note the invoice bills.
    /// </summary>
    public Guid? DeliveryNoteId { get; private set; }

    /// <summary>
    /// Gets the quote the invoice was created from.
    /// </summary>
    public Guid? QuoteId { get; private set; }

    /// <summary>
    /// Gets the invoice a credit note credits.
    /// </summary>
    public Guid? RelatedInvoiceId { get; private set; }

    /// <summary>
    /// Gets the free trade agreement the origin declaration refers to.
    /// </summary>
    public Guid? FreeTradeAgreementId { get; private set; }

    /// <summary>
    /// Gets the origin declaration printed on the document.
    /// </summary>
    public string? OriginDeclarationText { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the goods qualify for a duty exemption.
    /// </summary>
    public bool DutyExemptionEligible { get; private set; }

    /// <summary>
    /// Gets the Incoterm of the sale.
    /// </summary>
    public string? Incoterm { get; private set; }

    /// <summary>
    /// Gets the place the Incoterm refers to.
    /// </summary>
    public string? IncotermPlace { get; private set; }

    /// <summary>
    /// Gets the main carriage in the document currency.
    /// </summary>
    public decimal? FreightAmount { get; private set; }

    /// <summary>
    /// Gets the insurance in the document currency.
    /// </summary>
    public decimal? InsuranceAmount { get; private set; }

    /// <summary>
    /// Gets the time the invoice was issued.
    /// </summary>
    public DateTime? PostedAt { get; private set; }

    /// <summary>
    /// Gets the ledger entry of the issue, or <see langword="null"/> while the document books nothing in the ledger.
    /// </summary>
    public Guid? JournalEntryId { get; private set; }

    /// <summary>
    /// Gets the user who issued the invoice.
    /// </summary>
    public Guid? PostedBy { get; private set; }

    /// <summary>
    /// Gets the status of the latest eBill transmission.
    /// </summary>
    public string? EbillStatus { get; private set; }

    /// <summary>
    /// Gets the identifier of the latest eBill transmission.
    /// </summary>
    public string? EbillTransmissionId { get; private set; }

    /// <summary>
    /// Gets the time of the last eBill event.
    /// </summary>
    public DateTime? EbillLastEventAt { get; private set; }

    /// <summary>
    /// Gets the project the invoice bills (written by the project billing engine), or <see langword="null"/>.
    /// </summary>
    public Guid? ProjectId { get; private set; }

    /// <summary>
    /// Gets the project milestone the invoice bills, or <see langword="null"/>.
    /// </summary>
    public Guid? ProjectMilestoneId { get; private set; }

    /// <summary>
    /// Gets the CIG of the public administration (written by the school bookings of the adventure parks; the rest of the public administration module is not ported yet).
    /// </summary>
    public string? PaCig { get; private set; }

    /// <summary>
    /// Gets the CUP of the public administration (written by the school bookings of the adventure parks).
    /// </summary>
    public string? PaCup { get; private set; }

    /// <summary>
    /// Gets the reason the CIG is exempt (owned by the public administration slice, not ported yet).
    /// </summary>
    public string? PaCigExemptionReason { get; }

    /// <summary>
    /// Gets the reason the split payment is exempt (owned by the public administration slice, not ported yet).
    /// </summary>
    public string? PaSplitPaymentExemption { get; }

    /// <summary>
    /// Gets the type of the order reference block ("order" for a school trip).
    /// </summary>
    public string? PaReferenceBlock { get; private set; }

    /// <summary>
    /// Gets the identifier of the order reference.
    /// </summary>
    public string? PaReferenceId { get; private set; }

    /// <summary>
    /// Gets the date of the order reference (owned by the public administration slice, not ported yet).
    /// </summary>
    public DateOnly? PaReferenceDate { get; private set; }

    /// <summary>
    /// Gets the NSO order identifier (owned by the public administration slice, not ported yet).
    /// </summary>
    public string? NsoOrderId { get; }

    /// <summary>
    /// Gets the payment reference printed on the QR-bill, once one was produced.
    /// </summary>
    public string? QrReference { get; private set; }

    /// <summary>
    /// Gets the FatturaPA document type of a self-invoice or integration (TD16 to TD29), or <see langword="null"/> for a
    /// plain sales document.
    /// </summary>
    public string? DocumentType { get; private set; }

    /// <summary>
    /// Gets the received supplier invoice a self-invoice or integration was issued from.
    /// </summary>
    public Guid? SourcePassiveInvoiceId { get; private set; }

    /// <summary>
    /// Gets the VAT nature code stated on a self-invoice whose VAT rate is zero.
    /// </summary>
    public string? VatNature { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the document is an internal one that never goes to the exchange system
    /// (Laravel "sdi_excluded"), such as the receipt of an association fee.
    /// </summary>
    public bool ExcludedFromSdi { get; private set; }

    /// <summary>Gets a value indicating whether the virtual stamp duty applies.</summary>
    public bool StampDutyApplied { get; private set; }

    /// <summary>Gets the virtual stamp duty, when stored.</summary>
    public decimal? StampDutyAmount { get; private set; }

    /// <summary>Gets a value indicating whether the stamp duty is charged to the customer (added to the document total).</summary>
    public bool StampDutyCharged { get; private set; } = true;

    /// <summary>Gets a value indicating whether the principal withholds the ENASARCO contribution on the document.</summary>
    public bool EnasarcoEnabled { get; private set; }

    /// <summary>Gets the ENASARCO mandate type of the agent ("single_mandate" or "multi_mandate").</summary>
    public string? EnasarcoAgentType { get; private set; }

    /// <summary>Gets the share of the commissions withheld as ENASARCO contribution, as a percentage.</summary>
    public decimal? EnasarcoPercent { get; private set; }

    /// <summary>Gets the commissions subject to ENASARCO.</summary>
    public decimal? EnasarcoCommissions { get; private set; }

    /// <summary>Gets the ENASARCO commissions of documents written before <see cref="EnasarcoCommissions"/>.</summary>
    public decimal? EnasarcoBase { get; private set; }

    /// <summary>Gets the ENASARCO contribution withheld.</summary>
    public decimal EnasarcoAmount { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the document is a self-invoice or integration (it records VAT on a purchase and
    /// never opens a receivable).
    /// </summary>
    public bool IsSelfInvoice => DocumentType is not null && FiscalDocumentTypes.IsSelfInvoice(DocumentType);

    /// <summary>
    /// Gets a value indicating whether the document is a credit note.
    /// </summary>
    public bool IsCreditNote => string.Equals(InvoiceType, InvoiceTypes.CreditNote, StringComparison.Ordinal);

    /// <summary>
    /// Gets a value indicating whether the document is a proforma.
    /// </summary>
    public bool IsProforma => string.Equals(InvoiceType, InvoiceTypes.Proforma, StringComparison.Ordinal);

    /// <summary>
    /// Gets what the customer has to pay: the gross total, less the withheld ENASARCO contribution and, under split payment,
    /// less the VAT (Laravel "amountDue"). A self-invoice opens no item with the counterparty, so nothing is due on it.
    /// </summary>
    public decimal AmountDue => IsSelfInvoice && !IsCreditNote ? 0m : Payable();

    /// <summary>
    /// Gets what is left to collect (Laravel "outstandingAmount").
    /// </summary>
    public decimal OutstandingAmount => Math.Round(AmountDue - TotalPaid, 2, MidpointRounding.AwayFromZero);

    /// <inheritdoc/>
    public void AssignBranch(Guid? branchId) => BranchId = branchId;

    /// <summary>
    /// Records the transport zone surcharge included in the net total.
    /// </summary>
    /// <param name="amount">The surcharge.</param>
    public void SetTransportSurcharge(decimal amount) => TransportSurchargeAmount = amount;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Stores the Italian fiscal charges of the document.</summary>
    /// <param name="charges">The charges.</param>
    public void RecordFiscalCharges(InvoiceFiscalCharges charges)
    {
        ArgumentNullException.ThrowIfNull(charges);
        StampDutyApplied = charges.StampDutyApplied;
        StampDutyAmount = charges.StampDutyAmount;
        EnasarcoCommissions = charges.EnasarcoCommissions;
        EnasarcoAmount = charges.EnasarcoAmount;
        EnasarcoBase = charges.EnasarcoBase;
        EnasarcoEnabled = EnasarcoEnabled || charges.EnasarcoAmount > 0m;
    }

    /// <summary>
    /// Stores the fiscal options a request or a source document states; the amounts are derived at emission.
    /// </summary>
    /// <param name="stampDutyApplied">Whether the stamp duty is stated as due.</param>
    /// <param name="stampDutyCharged">Whether the stamp duty is charged to the customer.</param>
    /// <param name="enasarcoEnabled">Whether the ENASARCO contribution is withheld.</param>
    /// <param name="enasarcoAgentType">The mandate type, or <see langword="null"/> for the one of the company.</param>
    public void SetFiscalOptions(bool stampDutyApplied, bool stampDutyCharged, bool enasarcoEnabled, string? enasarcoAgentType)
    {
        StampDutyApplied = stampDutyApplied;
        StampDutyCharged = stampDutyCharged;
        EnasarcoEnabled = enasarcoEnabled;
        EnasarcoAgentType = CatalogText.Optional(enasarcoAgentType, ShortTextMaxLength, nameof(enasarcoAgentType));
    }

    /// <summary>Marks the document as one that is never transmitted to the exchange system.</summary>
    public void ExcludeFromSdi() => ExcludedFromSdi = true;

    /// <summary>
    /// Sets the VAT nature stated for the whole document.
    /// </summary>
    /// <param name="vatNature">The nature code, or <see langword="null"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The code is not an issuable VAT nature.</exception>
    public void SetVatNature(string? vatNature)
    {
        if (vatNature is not null && !VatNatures.IsIssuable(vatNature))
        {
            throw new ArgumentOutOfRangeException(nameof(vatNature), vatNature, "The VAT nature is not valid.");
        }

        VatNature = vatNature;
    }

    /// <summary>
    /// Records the stamp duty derived for the document.
    /// </summary>
    /// <param name="amount">The stamp duty.</param>
    public void RecordStampDuty(decimal amount)
    {
        StampDutyApplied = true;
        StampDutyAmount = amount;
    }

    /// <summary>
    /// Records the ENASARCO contribution derived for the document.
    /// </summary>
    /// <param name="commissionsBase">The commissions subject to the contribution.</param>
    /// <param name="percent">The share withheld, as a percentage.</param>
    /// <param name="amount">The contribution.</param>
    public void RecordEnasarco(decimal commissionsBase, decimal percent, decimal amount)
    {
        EnasarcoBase = commissionsBase;
        EnasarcoPercent = percent;
        EnasarcoAmount = amount;
    }

    /// <summary>
    /// Replaces the VAT and the grand total after the fiscal charges were derived; the receivable amount follows the amount due.
    /// </summary>
    /// <param name="totalTax">The total VAT.</param>
    /// <param name="totalGross">The grand total.</param>
    public void ApplyFiscalTotals(decimal totalTax, decimal totalGross)
    {
        TotalTax = totalTax;
        TotalGross = totalGross;
        ReceivableAmount = AmountDue;
    }

    /// <summary>
    /// Sets the due date.
    /// </summary>
    /// <param name="dueDate">The date, or <see langword="null"/>.</param>
    public void SetDueDate(DateOnly? dueDate) => DueDate = dueDate;

    /// <summary>
    /// Sets the notes.
    /// </summary>
    /// <param name="notes">The notes, or <see langword="null"/>.</param>
    public void SetNotes(string? notes) => Notes = CatalogText.Optional(notes, int.MaxValue, nameof(notes));

    /// <summary>
    /// Sets the print language frozen on the document.
    /// </summary>
    /// <param name="locale">The locale, or <see langword="null"/>.</param>
    public void SetLocale(string? locale) => Locale = CatalogText.Optional(locale, 10, nameof(locale));

    /// <summary>
    /// Sets the fiscal flags of the document.
    /// </summary>
    /// <param name="jurisdiction">The jurisdiction ("IT" or "CH").</param>
    /// <param name="splitPayment">Whether the VAT is paid to the tax office.</param>
    /// <param name="reverseCharge">Whether the reverse charge applies.</param>
    /// <exception cref="ArgumentOutOfRangeException">The jurisdiction is not "IT" or "CH".</exception>
    public void SetFiscalFlags(string jurisdiction, bool splitPayment, bool reverseCharge)
    {
        ArgumentNullException.ThrowIfNull(jurisdiction);
        var normalized = jurisdiction.Trim().ToUpperInvariant();
        if (normalized is not (JurisdictionItaly or JurisdictionSwitzerland))
        {
            throw new ArgumentOutOfRangeException(nameof(jurisdiction), jurisdiction, "The jurisdiction must be IT or CH.");
        }

        Jurisdiction = normalized;
        SplitPayment = splitPayment;
        ReverseCharge = reverseCharge;
    }

    /// <summary>
    /// Sets the payment details of the document.
    /// </summary>
    /// <param name="paymentTermId">The payment term of the company, or <see langword="null"/>.</param>
    /// <param name="paymentMethod">The payment method code, or <see langword="null"/>.</param>
    /// <param name="paymentTerms">The payment conditions code, or <see langword="null"/>.</param>
    public void SetPaymentDetails(Guid? paymentTermId, string? paymentMethod, string? paymentTerms)
    {
        PaymentTermId = paymentTermId;
        PaymentMethod = CatalogText.Optional(paymentMethod, ShortTextMaxLength, nameof(paymentMethod));
        PaymentTerms = CatalogText.Optional(paymentTerms, ShortTextMaxLength, nameof(paymentTerms));
    }

    /// <summary>
    /// Sets the bank the customer pays to.
    /// </summary>
    /// <param name="bankName">The bank name, or <see langword="null"/>.</param>
    /// <param name="bankIban">The IBAN, or <see langword="null"/>.</param>
    public void SetBankDetails(string? bankName, string? bankIban)
    {
        BankName = CatalogText.Optional(bankName, ShortTextMaxLength, nameof(bankName));
        BankIban = CatalogText.Optional(bankIban, BankIbanMaxLength, nameof(bankIban));
    }

    /// <summary>
    /// Sets the exchange rate stated by the request.
    /// </summary>
    /// <param name="rate">The rate (greater than zero).</param>
    /// <param name="source">Where the rate comes from.</param>
    /// <exception cref="ArgumentOutOfRangeException">The rate is not greater than zero.</exception>
    public void SetExchangeRate(decimal rate, string source)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(rate, 0m);
        ExchangeRate = rate;
        ExchangeRateSource = CatalogText.Required(source, ShortTextMaxLength, nameof(source));
    }

    /// <summary>
    /// Freezes the exchange rate at issue: once frozen it never changes, a rate stated on the document is kept.
    /// </summary>
    /// <param name="rate">The rate (greater than zero).</param>
    /// <param name="source">Where the rate comes from.</param>
    /// <param name="date">The date of the rate.</param>
    /// <exception cref="ArgumentOutOfRangeException">The rate is not greater than zero.</exception>
    public void FreezeExchangeRate(decimal rate, string source, DateOnly date)
    {
        SetExchangeRate(rate, source);
        ExchangeRateDate = date;
    }

    /// <summary>
    /// Links the invoice to the declaration of intent that covers it.
    /// </summary>
    /// <param name="declarationOfIntentId">The declaration, or <see langword="null"/>.</param>
    public void LinkDeclaration(Guid? declarationOfIntentId) => DeclarationOfIntentId = declarationOfIntentId;

    /// <summary>
    /// Approves a draft: it waits to be issued.
    /// </summary>
    /// <exception cref="BusinessRuleViolationException">The invoice is not a draft.</exception>
    public void Approve()
    {
        if (!string.Equals(Status, InvoiceStatuses.Draft, StringComparison.Ordinal))
        {
            throw new BusinessRuleViolationException($"An invoice in status {Status} cannot be approved: only a draft can.");
        }

        ChangeStatus(InvoiceStatuses.Approved);
    }

    /// <summary>
    /// Sets the foreign trade data of the document.
    /// </summary>
    /// <param name="incoterm">The Incoterm code, or <see langword="null"/>.</param>
    /// <param name="incotermPlace">The place, or <see langword="null"/>.</param>
    /// <param name="freightAmount">The main carriage, or <see langword="null"/>.</param>
    /// <param name="insuranceAmount">The insurance, or <see langword="null"/>.</param>
    /// <param name="freeTradeAgreementId">The free trade agreement, or <see langword="null"/>.</param>
    /// <param name="originDeclarationText">The origin declaration, or <see langword="null"/>.</param>
    /// <param name="dutyExemptionEligible">Whether the goods qualify for a duty exemption.</param>
    /// <exception cref="ArgumentOutOfRangeException">The code is not an Incoterm, or an amount is negative.</exception>
    public void SetForeignTrade(
        string? incoterm,
        string? incotermPlace,
        decimal? freightAmount,
        decimal? insuranceAmount,
        Guid? freeTradeAgreementId,
        string? originDeclarationText,
        bool dutyExemptionEligible)
    {
        if (incoterm is not null && !Incoterms.IsValid(incoterm))
        {
            throw new ArgumentOutOfRangeException(nameof(incoterm), incoterm, "The Incoterm is not valid.");
        }

        if (freightAmount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(freightAmount), freightAmount, "The freight cannot be negative.");
        }

        if (insuranceAmount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(insuranceAmount), insuranceAmount, "The insurance cannot be negative.");
        }

        Incoterm = incoterm;
        IncotermPlace = CatalogText.Optional(incotermPlace, IncotermPlaceMaxLength, nameof(incotermPlace));
        FreightAmount = freightAmount;
        InsuranceAmount = insuranceAmount;
        FreeTradeAgreementId = freeTradeAgreementId;
        OriginDeclarationText = CatalogText.Optional(originDeclarationText, int.MaxValue, nameof(originDeclarationText));
        DutyExemptionEligible = dutyExemptionEligible;
    }

    /// <summary>
    /// Links the invoice to the documents it was created from.
    /// </summary>
    /// <param name="quoteId">The quote, or <see langword="null"/>.</param>
    /// <param name="salesOrderId">The sales order, or <see langword="null"/>.</param>
    /// <param name="deliveryNoteId">The delivery note, or <see langword="null"/>.</param>
    /// <param name="proformaId">The proforma, or <see langword="null"/>.</param>
    /// <param name="relatedInvoiceId">The invoice a credit note credits, or <see langword="null"/>.</param>
    public void SetSources(Guid? quoteId, Guid? salesOrderId, Guid? deliveryNoteId, Guid? proformaId, Guid? relatedInvoiceId)
    {
        QuoteId = quoteId;
        SalesOrderId = salesOrderId;
        DeliveryNoteId = deliveryNoteId;
        ProformaId = proformaId;
        RelatedInvoiceId = relatedInvoiceId;
    }

    /// <summary>
    /// Sets the order reference an invoice to the public administration carries (DatiOrdineAcquisto): the document identifier and
    /// date, the CUP and the CIG.
    /// </summary>
    /// <param name="block">The type of the reference block ("order").</param>
    /// <param name="referenceId">The identifier of the referenced document.</param>
    /// <param name="referenceDate">The date of the referenced document.</param>
    /// <param name="cup">The CUP, or <see langword="null"/>.</param>
    /// <param name="cig">The CIG, or <see langword="null"/>.</param>
    public void SetPublicAdministrationReference(string? block, string? referenceId, DateOnly? referenceDate, string? cup, string? cig)
    {
        PaReferenceBlock = CatalogText.Optional(block, ShortTextMaxLength, nameof(block));
        PaReferenceId = CatalogText.Optional(referenceId, ShortTextMaxLength, nameof(referenceId));
        PaReferenceDate = referenceDate;
        PaCup = CatalogText.Optional(cup, ShortTextMaxLength, nameof(cup));
        PaCig = CatalogText.Optional(cig, ShortTextMaxLength, nameof(cig));
    }

    /// <summary>
    /// Links the invoice to the project it bills (the project billing engine of the projects module).
    /// </summary>
    /// <param name="projectId">The project.</param>
    /// <param name="milestoneId">The milestone billed, or <see langword="null"/>.</param>
    public void LinkProject(Guid projectId, Guid? milestoneId)
    {
        ProjectId = projectId;
        ProjectMilestoneId = milestoneId;
    }

    /// <summary>
    /// Marks the invoice as a down-payment invoice.
    /// </summary>
    public void MarkDeposit() => IsDeposit = true;

    /// <summary>
    /// Keeps the reference printed on the QR-bill, so that the credit that quotes it can be matched to the invoice.
    /// </summary>
    /// <param name="reference">The QR or creditor reference, without spaces.</param>
    public void RememberQrReference(string reference)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(reference);
        QrReference = CatalogText.Required(reference, QrReferenceMaxLength, nameof(reference));
    }

    /// <summary>
    /// Records the outcome of the preferential origin evaluation.
    /// </summary>
    /// <param name="freeTradeAgreementId">The agreement that applies, when any.</param>
    /// <param name="declarationText">The origin declaration, when one may be written.</param>
    /// <param name="dutyExemptionEligible">Whether the goods qualify for the preferential duty.</param>
    public void ApplyOriginDeclaration(Guid? freeTradeAgreementId, string? declarationText, bool dutyExemptionEligible)
    {
        FreeTradeAgreementId = freeTradeAgreementId;
        OriginDeclarationText = CatalogText.Optional(declarationText, int.MaxValue, nameof(declarationText));
        DutyExemptionEligible = dutyExemptionEligible;
    }

    /// <summary>
    /// Records the delivery state of the latest eBill transmission; the issued document itself does not change.
    /// </summary>
    /// <param name="status">The status of the transmission.</param>
    /// <param name="transmissionId">The transmission.</param>
    /// <param name="at">When it changed.</param>
    public void RecordEbillDelivery(string status, Guid transmissionId, DateTime at)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(status);
        EbillStatus = status;
        EbillTransmissionId = transmissionId.ToString("D");
        EbillLastEventAt = at;
    }

    /// <summary>
    /// Marks the invoice as the self-invoice or integration of a received supplier invoice. Nothing is collected on it, so
    /// issuing it opens no receivable.
    /// </summary>
    /// <param name="documentType">The FatturaPA document type (TD16 to TD29).</param>
    /// <param name="sourcePassiveInvoiceId">The received invoice the document is issued from, or <see langword="null"/> when there is none (TD22, TD23 extractions).</param>
    /// <param name="vatNature">The VAT nature code, or <see langword="null"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The document type or the VAT nature is not valid.</exception>
    public void MarkSelfInvoice(string documentType, Guid? sourcePassiveInvoiceId, string? vatNature)
    {
        ArgumentNullException.ThrowIfNull(documentType);
        if (!FiscalDocumentTypes.IsKnown(documentType))
        {
            throw new ArgumentOutOfRangeException(nameof(documentType), documentType, "The document type is not valid.");
        }

        if (vatNature is not null && !VatNatures.IsIssuable(vatNature))
        {
            throw new ArgumentOutOfRangeException(nameof(vatNature), vatNature, "The VAT nature is not valid.");
        }

        DocumentType = documentType;
        SourcePassiveInvoiceId = sourcePassiveInvoiceId;
        VatNature = vatNature;
    }

    /// <summary>
    /// Stores the fiscal number taken from the series.
    /// </summary>
    /// <param name="fiscalYear">The fiscal year of the series.</param>
    /// <param name="sequentialNumber">The sequential number inside the series.</param>
    public void SetNumbering(int fiscalYear, int sequentialNumber)
    {
        FiscalYear = fiscalYear;
        SequentialNumber = sequentialNumber;
    }

    /// <summary>
    /// Determines whether the document still waits for its series number.
    /// </summary>
    /// <returns><see langword="true"/> for a provisional number.</returns>
    public bool HasDraftNumber() => InvoiceNumber.StartsWith(DraftNumberPrefix, StringComparison.Ordinal);

    /// <summary>
    /// Replaces the provisional number of a draft with the number of its series, when it is posted.
    /// </summary>
    /// <param name="invoiceNumber">The series number.</param>
    /// <param name="fiscalYear">The fiscal year of the series.</param>
    /// <param name="sequentialNumber">The sequential number inside the series.</param>
    /// <exception cref="InvalidOperationException">The number is not provisional.</exception>
    public void AssignIssueNumber(string invoiceNumber, int fiscalYear, int sequentialNumber)
    {
        if (!HasDraftNumber())
        {
            throw new InvalidOperationException("Only a provisional number can be replaced.");
        }

        InvoiceNumber = CatalogText.Required(invoiceNumber, ShortTextMaxLength, nameof(invoiceNumber));
        SetNumbering(fiscalYear, sequentialNumber);
    }

    /// <summary>
    /// Links the ledger entry that booked the issue of the document.
    /// </summary>
    /// <param name="journalEntryId">The entry, or <see langword="null"/> when nothing was booked.</param>
    public void LinkJournalEntry(Guid? journalEntryId) => JournalEntryId = journalEntryId;

    /// <summary>
    /// Stores the totals computed from the lines; the receivable amount starts as the amount due.
    /// </summary>
    /// <param name="subtotal">The total before discounts and taxes.</param>
    /// <param name="discountAmount">The total discount.</param>
    /// <param name="totalNet">The net total.</param>
    /// <param name="totalTax">The total VAT.</param>
    /// <param name="totalGross">The grand total.</param>
    public void SetTotals(decimal subtotal, decimal discountAmount, decimal totalNet, decimal totalTax, decimal totalGross)
    {
        Subtotal = subtotal;
        DiscountAmount = discountAmount;
        TotalNet = totalNet;
        TotalTax = totalTax;
        TotalGross = totalGross;
        ReceivableAmount = AmountDue;
    }

    /// <summary>
    /// Moves the invoice to another status; staying in the same status is allowed.
    /// </summary>
    /// <param name="status">The target status.</param>
    /// <exception cref="BusinessRuleViolationException">The state machine does not allow the move.</exception>
    public void ChangeStatus(string status)
    {
        ArgumentNullException.ThrowIfNull(status);
        if (!InvoiceStatuses.Machine.Allows(Status, status))
        {
            throw new BusinessRuleViolationException(
                InvalidStatusTransitionCode,
                $"An invoice cannot move from {Status} to {status}.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = Status, ["to"] = status });
        }

        Status = status;
    }

    /// <summary>
    /// Issues the invoice: it becomes posted and final. A credit note is settled by the issue (nothing is left to collect).
    /// </summary>
    /// <param name="at">The time of the issue.</param>
    /// <param name="by">The user who issues the invoice, or <see langword="null"/>.</param>
    /// <exception cref="BusinessRuleViolationException">A proforma, or an invoice in a status that cannot be posted.</exception>
    public void Issue(DateTime at, Guid? by)
    {
        if (IsProforma)
        {
            throw new BusinessRuleViolationException(
                InvalidStatusTransitionCode,
                "A proforma cannot be issued: convert it into an invoice.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = Status, ["to"] = InvoiceStatuses.Posted });
        }

        ChangeStatus(InvoiceStatuses.Posted);
        PostedAt = at;
        PostedBy = by;
        if (IsCreditNote)
        {
            TotalPaid = TotalGross;
            PaymentStatus = InvoiceStatuses.Paid;
            ReceivableAmount = 0m;
        }
        else if (IsSelfInvoice)
        {
            ReceivableAmount = 0m;
        }
    }

    /// <summary>
    /// Re-derives the payment status from the collected amount (Laravel "RecordPayment::recalculate").
    /// </summary>
    /// <param name="totalPaid">What was collected so far.</param>
    public void ApplyCollected(decimal totalPaid)
    {
        TotalPaid = totalPaid;
        if (totalPaid <= 0m)
        {
            PaymentStatus = InvoiceStatuses.Unpaid;
            return;
        }

        PaymentStatus = totalPaid >= AmountDue ? InvoiceStatuses.Paid : InvoiceStatuses.PartiallyPaid;
    }

    private static string RequireType(string invoiceType)
    {
        ArgumentNullException.ThrowIfNull(invoiceType);
        return InvoiceTypes.All.Contains(invoiceType, StringComparer.Ordinal)
            ? invoiceType
            : throw new ArgumentOutOfRangeException(nameof(invoiceType), invoiceType, "The invoice type is not valid.");
    }

    private static string NormalizeCurrency(string currency)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);
        var trimmed = currency.Trim();
        return trimmed.Length == 3
            ? trimmed.ToUpperInvariant()
            : throw new ArgumentOutOfRangeException(nameof(currency), currency, "The currency must be a three-letter ISO 4217 code.");
    }

    private decimal Payable()
    {
        var withheld = EnasarcoEnabled ? EnasarcoAmount : 0m;
        var splitVat = SplitPayment ? TotalTax : 0m;
        return Math.Round(TotalGross - withheld - splitVat, 2, MidpointRounding.AwayFromZero);
    }
}
