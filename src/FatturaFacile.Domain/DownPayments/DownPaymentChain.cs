// <copyright file="DownPaymentChain.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DownPayments;

/// <summary>
/// A down-payment chain (table "down_payment_chains", Laravel "DownPaymentChain"): a source document (sales order, quote or contract)
/// with its payment plan, the advance invoices, deposits and credit notes issued against it and, at the end, the final settlement
/// invoice that deducts them.
/// </summary>
public sealed class DownPaymentChain : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The longest chain number.</summary>
    public const int NumberMaxLength = 40;

    /// <summary>The longest note.</summary>
    public const int NotesMaxLength = 2000;

    /// <summary>The jurisdiction of Italy.</summary>
    public const string JurisdictionItaly = "IT";

    /// <summary>The jurisdiction of Switzerland.</summary>
    public const string JurisdictionSwitzerland = "CH";

    /// <summary>
    /// Initializes a new instance of the <see cref="DownPaymentChain"/> class, a draft.
    /// </summary>
    /// <param name="chainNumber">The number, from the "down_payment_chain" series.</param>
    /// <param name="sourceType">The kind of source, see <see cref="SourceTypes"/>.</param>
    /// <param name="sourceId">The source document.</param>
    /// <param name="customerId">The customer.</param>
    /// <param name="currency">The currency.</param>
    /// <param name="jurisdiction">The jurisdiction, "IT" or "CH".</param>
    public DownPaymentChain(string chainNumber, string sourceType, Guid sourceId, Guid customerId, string currency, string jurisdiction)
    {
        ArgumentNullException.ThrowIfNull(chainNumber);
        ArgumentNullException.ThrowIfNull(sourceType);
        ArgumentNullException.ThrowIfNull(currency);
        ArgumentNullException.ThrowIfNull(jurisdiction);
        ChainNumber = chainNumber;
        SourceType = sourceType;
        SourceId = sourceId;
        CustomerId = customerId;
        Currency = currency;
        Jurisdiction = jurisdiction;
        Status = ChainStatuses.Draft;
    }

    /// <summary>Initializes a new instance of the <see cref="DownPaymentChain"/> class for the persistence layer.</summary>
    private DownPaymentChain()
    {
        ChainNumber = string.Empty;
        SourceType = SourceTypes.SalesOrder;
        Currency = "EUR";
        Jurisdiction = JurisdictionItaly;
        Status = ChainStatuses.Draft;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the number.</summary>
    public string ChainNumber { get; }

    /// <summary>Gets the kind of source.</summary>
    public string SourceType { get; }

    /// <summary>Gets the source document.</summary>
    public Guid SourceId { get; }

    /// <summary>Gets the number of the source document.</summary>
    public string? SourceNumber { get; private set; }

    /// <summary>Gets the order the invoices bill: the source, or the order of a converted quote.</summary>
    public Guid? SalesOrderId { get; private set; }

    /// <summary>Gets the customer.</summary>
    public Guid CustomerId { get; }

    /// <summary>Gets the name of the customer when the chain was opened.</summary>
    public string? CustomerName { get; private set; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; }

    /// <summary>Gets the jurisdiction, "IT" or "CH".</summary>
    public string Jurisdiction { get; }

    /// <summary>Gets the net of the source.</summary>
    public decimal TotalContractNet { get; private set; }

    /// <summary>Gets the VAT of the source.</summary>
    public decimal TotalContractVat { get; private set; }

    /// <summary>Gets the gross of the source.</summary>
    public decimal TotalContractGross { get; private set; }

    /// <summary>Gets the earnest money held.</summary>
    public decimal TotalEarnestDepositsHeld { get; private set; }

    /// <summary>Gets the security deposits held.</summary>
    public decimal TotalSecurityDepositsHeld { get; private set; }

    /// <summary>Gets the net of the advance invoices.</summary>
    public decimal TotalAdvanceInvoicedNet { get; private set; }

    /// <summary>Gets the VAT of the advance invoices.</summary>
    public decimal TotalAdvanceInvoicedVat { get; private set; }

    /// <summary>Gets the gross of the advance invoices.</summary>
    public decimal TotalAdvanceInvoicedGross { get; private set; }

    /// <summary>Gets the gross taken back by credit notes.</summary>
    public decimal TotalCreditedAdvancesGross { get; private set; }

    /// <summary>Gets the gross still open on the order.</summary>
    public decimal ResidualOrderGross { get; private set; }

    /// <summary>Gets the status, see <see cref="ChainStatuses"/>.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the net of the source per VAT rate when the chain was opened, as a JSON object ("22.00": 1000.00).</summary>
    public string? VatBasesJson { get; private set; }

    /// <summary>Gets the supply of a contract source, as a JSON list of lines.</summary>
    public string? SupplyLinesJson { get; private set; }

    /// <summary>Gets the final settlement invoice.</summary>
    public Guid? FinalInvoiceId { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Describes the source and the customer.</summary>
    /// <param name="sourceNumber">The number of the source document.</param>
    /// <param name="salesOrderId">The order the invoices bill.</param>
    /// <param name="customerName">The name of the customer.</param>
    public void DescribeSource(string? sourceNumber, Guid? salesOrderId, string? customerName)
    {
        SourceNumber = sourceNumber;
        SalesOrderId = salesOrderId;
        CustomerName = customerName;
    }

    /// <summary>Stores what the source holds.</summary>
    /// <param name="vatBasesJson">The net per VAT rate, as JSON.</param>
    /// <param name="supplyLinesJson">The supply of a contract, as JSON.</param>
    public void StoreSupply(string vatBasesJson, string? supplyLinesJson)
    {
        VatBasesJson = vatBasesJson;
        SupplyLinesJson = supplyLinesJson;
    }

    /// <summary>Sets the notes.</summary>
    /// <param name="notes">The notes, or <see langword="null"/>.</param>
    public void SetNotes(string? notes) => Notes = notes;

    /// <summary>Applies the totals derived from the links and deposits, and the status they imply.</summary>
    /// <param name="totals">The totals.</param>
    /// <param name="status">The status.</param>
    public void ApplyLedger(ChainTotals totals, string status)
    {
        ArgumentNullException.ThrowIfNull(totals);
        ArgumentNullException.ThrowIfNull(status);
        TotalContractNet = totals.ContractNet;
        TotalContractVat = totals.ContractVat;
        TotalContractGross = totals.ContractNet + totals.ContractVat;
        TotalAdvanceInvoicedNet = totals.AdvanceNet;
        TotalAdvanceInvoicedVat = totals.AdvanceVat;
        TotalAdvanceInvoicedGross = totals.AdvanceNet + totals.AdvanceVat;
        TotalCreditedAdvancesGross = totals.CreditedGross;
        TotalEarnestDepositsHeld = totals.EarnestHeld;
        TotalSecurityDepositsHeld = totals.SecurityHeld;
        ResidualOrderGross = totals.ResidualGross;
        Status = status;
    }

    /// <summary>Cancels the chain.</summary>
    public void Cancel() => Status = ChainStatuses.Cancelled;

    /// <summary>Records the final settlement invoice.</summary>
    /// <param name="invoiceId">The invoice.</param>
    public void RecordFinalInvoice(Guid invoiceId) => FinalInvoiceId = invoiceId;
}
