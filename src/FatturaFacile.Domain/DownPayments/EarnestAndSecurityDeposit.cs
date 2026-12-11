// <copyright file="EarnestAndSecurityDeposit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DownPayments;

/// <summary>
/// An earnest money deposit (caparra confirmatoria) or security deposit (deposito cauzionale) received from the customer (table
/// "earnest_and_security_deposits", Laravel "EarnestAndSecurityDeposit"): a liability outside the VAT scope until it is imputed to the
/// price, forfeited or refunded.
/// </summary>
public sealed class EarnestAndSecurityDeposit : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The longest note.</summary>
    public const int NotesMaxLength = 2000;

    /// <summary>
    /// Initializes a new instance of the <see cref="EarnestAndSecurityDeposit"/> class, issued and not paid.
    /// </summary>
    /// <param name="chainId">The chain.</param>
    /// <param name="depositType">The kind of deposit, see <see cref="DepositTypes"/>.</param>
    /// <param name="receiptNumber">The number of the receipt.</param>
    /// <param name="issueDate">The date of the receipt.</param>
    /// <param name="amount">The amount.</param>
    /// <param name="currency">The currency.</param>
    public EarnestAndSecurityDeposit(Guid chainId, string depositType, string receiptNumber, DateOnly issueDate, decimal amount, string currency)
    {
        ArgumentNullException.ThrowIfNull(depositType);
        ArgumentNullException.ThrowIfNull(receiptNumber);
        ArgumentNullException.ThrowIfNull(currency);
        ChainId = chainId;
        DepositType = depositType;
        ReceiptNumber = receiptNumber;
        IssueDate = issueDate;
        Amount = amount;
        Currency = currency;
        PaymentAccount = PaymentAccounts.Bank;
        Status = DepositStatuses.IssuedUnpaid;
    }

    /// <summary>Initializes a new instance of the <see cref="EarnestAndSecurityDeposit"/> class for the persistence layer.</summary>
    private EarnestAndSecurityDeposit()
    {
        DepositType = DepositTypes.EarnestMoney;
        ReceiptNumber = string.Empty;
        Currency = "EUR";
        PaymentAccount = PaymentAccounts.Bank;
        Status = DepositStatuses.IssuedUnpaid;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the chain.</summary>
    public Guid ChainId { get; }

    /// <summary>Gets the installment that asked for the deposit.</summary>
    public Guid? InstallmentId { get; private set; }

    /// <summary>Gets the kind of deposit.</summary>
    public string DepositType { get; }

    /// <summary>Gets the number of the receipt.</summary>
    public string ReceiptNumber { get; }

    /// <summary>Gets the date of the receipt.</summary>
    public DateOnly IssueDate { get; }

    /// <summary>Gets the day the money came in.</summary>
    public DateOnly? PaymentDate { get; private set; }

    /// <summary>Gets the amount.</summary>
    public decimal Amount { get; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; }

    /// <summary>Gets the VAT exemption code ("N1" in Italy, "OUT_OF_SCOPE" in Switzerland).</summary>
    public string? VatExemptionCode { get; private set; }

    /// <summary>Gets a value indicating whether the receipt bears the virtual stamp duty.</summary>
    public bool MarcaDaBolloApplied { get; private set; }

    /// <summary>Gets the stamp duty.</summary>
    public decimal MarcaDaBolloAmount { get; private set; }

    /// <summary>Gets the account the money moves on, see <see cref="PaymentAccounts"/>.</summary>
    public string PaymentAccount { get; private set; }

    /// <summary>Gets the status, see <see cref="DepositStatuses"/>.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the advance invoice an imputed deposit became.</summary>
    public Guid? ConvertedInvoiceId { get; private set; }

    /// <summary>Gets the ledger entry of the receipt.</summary>
    public Guid? JournalEntryId { get; private set; }

    /// <summary>Gets the ledger entry of the resolution.</summary>
    public Guid? ResolutionJournalEntryId { get; private set; }

    /// <summary>Gets the resolution, see <see cref="DepositResolutions"/>.</summary>
    public string? Resolution { get; private set; }

    /// <summary>Gets the day the deposit was resolved.</summary>
    public DateOnly? ResolvedAt { get; private set; }

    /// <summary>Gets the penalty paid on a double refund.</summary>
    public decimal PenaltyAmount { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Sets the installment, the account and the notes of the receipt.</summary>
    /// <param name="installmentId">The installment.</param>
    /// <param name="paymentAccount">The account, "bank" or "cash".</param>
    /// <param name="notes">The notes.</param>
    public void Describe(Guid? installmentId, string paymentAccount, string? notes)
    {
        ArgumentNullException.ThrowIfNull(paymentAccount);
        InstallmentId = installmentId;
        PaymentAccount = paymentAccount;
        Notes = notes;
    }

    /// <summary>Sets the VAT exemption and the stamp duty of the receipt.</summary>
    /// <param name="exemptionCode">The exemption code.</param>
    /// <param name="stampApplied">Whether the stamp duty applies.</param>
    /// <param name="stampAmount">The stamp duty.</param>
    public void SetFiscalTreatment(string exemptionCode, bool stampApplied, decimal stampAmount)
    {
        VatExemptionCode = exemptionCode;
        MarcaDaBolloApplied = stampApplied;
        MarcaDaBolloAmount = stampAmount;
    }

    /// <summary>Changes the account the money moves on.</summary>
    /// <param name="paymentAccount">The account.</param>
    public void ChangePaymentAccount(string paymentAccount)
    {
        ArgumentNullException.ThrowIfNull(paymentAccount);
        PaymentAccount = paymentAccount;
    }

    /// <summary>Records the collection: the money is held.</summary>
    /// <param name="paymentDate">The day the money came in.</param>
    /// <param name="journalEntryId">The ledger entry.</param>
    public void MarkCollected(DateOnly paymentDate, Guid journalEntryId)
    {
        PaymentDate = paymentDate;
        Status = DepositStatuses.HeldActive;
        JournalEntryId = journalEntryId;
    }

    /// <summary>Records how the deposit left the books.</summary>
    /// <param name="status">The new status.</param>
    /// <param name="journalEntryId">The ledger entry of the resolution.</param>
    /// <param name="penalty">The penalty of a double refund.</param>
    /// <param name="convertedInvoiceId">The advance invoice of an imputation.</param>
    public void Release(string status, Guid journalEntryId, decimal penalty, Guid? convertedInvoiceId)
    {
        ArgumentNullException.ThrowIfNull(status);
        Status = status;
        ResolutionJournalEntryId = journalEntryId;
        PenaltyAmount = penalty;
        ConvertedInvoiceId = convertedInvoiceId;
    }

    /// <summary>Records the resolution chosen.</summary>
    /// <param name="resolution">The resolution.</param>
    /// <param name="date">The day.</param>
    /// <param name="notes">The notes, kept when <see langword="null"/>.</param>
    public void Resolve(string resolution, DateOnly date, string? notes)
    {
        ArgumentNullException.ThrowIfNull(resolution);
        Resolution = resolution;
        ResolvedAt = date;
        Notes = notes ?? Notes;
    }
}
