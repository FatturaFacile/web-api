// <copyright file="BankAccount.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Banking;

/// <summary>
/// A bank account of the company (table "bank_accounts"), as far as the banking slice needs it: the statements are filed under
/// the account whose IBAN they carry, and the account links the ledger account ("gl_account_id") that the postings of the
/// bank statements, of the manual supplier payments and of the customer receipts debit or credit. The account management of the
/// treasury module is not ported yet.
/// </summary>
/// <param name="bankName">The name of the bank.</param>
/// <param name="iban">The IBAN (stored without spaces, in capitals).</param>
public sealed class BankAccount(string bankName, string iban) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the bank name.
    /// </summary>
    public const int BankNameMaxLength = 255;

    /// <summary>
    /// The maximum length of an IBAN.
    /// </summary>
    public const int IbanMaxLength = 34;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the name of the bank.
    /// </summary>
    public string BankName { get; private set; } = CatalogText.Required(bankName, BankNameMaxLength, nameof(bankName));

    /// <summary>
    /// Gets the IBAN, without spaces and in capitals.
    /// </summary>
    public string Iban { get; } = CatalogText.Required(IbanChecks.Normalize(iban), IbanMaxLength, nameof(iban));

    /// <summary>
    /// Gets the currency of the account.
    /// </summary>
    public string Currency { get; private set; } = "EUR";

    /// <summary>
    /// Gets the ledger account of the bank ("gl_account_id"), or <see langword="null"/> while it is not linked.
    /// </summary>
    public Guid? GlAccountId { get; private set; }

    /// <summary>
    /// Gets a value indicating whether this is the default account of the company.
    /// </summary>
    public bool IsDefault { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the account is in use.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>
    /// Gets the opening balance.
    /// </summary>
    public decimal OpeningBalance { get; private set; }

    /// <summary>
    /// Gets the branch of the bank, or <see langword="null"/>.
    /// </summary>
    public string? BranchName { get; private set; }

    /// <summary>
    /// Gets the BIC or SWIFT code, or <see langword="null"/>.
    /// </summary>
    public string? BicSwift { get; private set; }

    /// <summary>
    /// Gets the QR-IBAN the QR-bill references are issued on, or <see langword="null"/>.
    /// </summary>
    public string? QrIban { get; private set; }

    /// <summary>
    /// Gets the institution identifier of the QR-IBAN, or <see langword="null"/>.
    /// </summary>
    public string? QrIid { get; private set; }

    /// <summary>
    /// Gets the BESR participant number, or <see langword="null"/>.
    /// </summary>
    public string? BesrId { get; private set; }

    /// <summary>
    /// Gets the preferred pain.001 version ("03" or "09"), or <see langword="null"/>.
    /// </summary>
    public string? PreferredPainVersion { get; private set; }

    /// <summary>
    /// Gets the amount difference the automatic reconciliation accepts, or <see langword="null"/>.
    /// </summary>
    public decimal? ReconciliationTolerance { get; private set; }

    /// <summary>
    /// Gets the largest bank fee the reconciliation deducts, or <see langword="null"/>.
    /// </summary>
    public decimal? ReconciliationMaxFee { get; private set; }

    /// <summary>
    /// Gets the local account number, or <see langword="null"/>.
    /// </summary>
    public string? AccountNumber { get; private set; }

    /// <summary>
    /// Gets the type of the account, see <see cref="BankAccountTypes"/>.
    /// </summary>
    public string AccountType { get; private set; } = BankAccountTypes.Checking;

    /// <summary>
    /// Gets the overdraft limit.
    /// </summary>
    public decimal OverdraftLimit { get; private set; }

    /// <summary>
    /// Gets the credit line limit.
    /// </summary>
    public decimal CreditLineLimit { get; private set; }

    /// <summary>
    /// Gets the running balance of the account.
    /// </summary>
    public decimal CurrentBalance { get; private set; }

    /// <summary>
    /// Gets the balance the company can use.
    /// </summary>
    public decimal AvailableBalance { get; private set; }

    /// <summary>Gets the credit line for discount and SBF (castelletto) of the bank.</summary>
    public decimal CastellettoCeiling { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the account is the header of a cash pool.
    /// </summary>
    public bool IsPoolHeader => string.Equals(AccountType, BankAccountTypes.CashPoolHeader, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Sets the castelletto ceiling.</summary>
    /// <param name="ceiling">The ceiling.</param>
    public void SetCastellettoCeiling(decimal ceiling) => CastellettoCeiling = ceiling;

    /// <summary>
    /// Sets the currency, the ledger link and the flags of the account.
    /// </summary>
    /// <param name="currency">The ISO 4217 currency code.</param>
    /// <param name="glAccountId">The ledger account of the bank, or <see langword="null"/>.</param>
    /// <param name="isDefault">Whether this is the default account.</param>
    /// <param name="isActive">Whether the account is in use.</param>
    public void Configure(string currency, Guid? glAccountId, bool isDefault, bool isActive)
    {
        Currency = CatalogText.Required(currency, 3, nameof(currency)).ToUpperInvariant();
        GlAccountId = glAccountId;
        IsDefault = isDefault;
        IsActive = isActive;
    }

    /// <summary>
    /// Sets the opening balance.
    /// </summary>
    /// <param name="openingBalance">The balance.</param>
    public void SetOpeningBalance(decimal openingBalance) => OpeningBalance = openingBalance;

    /// <summary>
    /// Changes the name of the bank.
    /// </summary>
    /// <param name="newBankName">The name.</param>
    public void Rename(string newBankName) => BankName = CatalogText.Required(newBankName, BankNameMaxLength, nameof(newBankName));

    /// <summary>
    /// Sets the descriptive fields and the limits of the account.
    /// </summary>
    /// <param name="details">The details.</param>
    public void Describe(BankAccountDetails details)
    {
        ArgumentNullException.ThrowIfNull(details);
        BranchName = details.BranchName;
        BicSwift = details.BicSwift;
        QrIban = details.QrIban;
        QrIid = details.QrIid;
        BesrId = details.BesrId;
        PreferredPainVersion = details.PreferredPainVersion;
        ReconciliationTolerance = details.ReconciliationTolerance;
        ReconciliationMaxFee = details.ReconciliationMaxFee;
        AccountNumber = details.AccountNumber;
        AccountType = CatalogText.Required(details.AccountType, 20, nameof(details));
        OverdraftLimit = details.OverdraftLimit;
        CreditLineLimit = details.CreditLineLimit;
    }

    /// <summary>
    /// Opens the account with a balance: the opening, the running and the available balance all start at it.
    /// </summary>
    /// <param name="openingBalance">The balance.</param>
    public void OpenWith(decimal openingBalance)
    {
        OpeningBalance = openingBalance;
        CurrentBalance = openingBalance;
        AvailableBalance = openingBalance;
    }

    /// <summary>
    /// Adds a movement to the running and the available balance.
    /// </summary>
    /// <param name="amount">The signed amount: positive money in, negative money out.</param>
    public void ApplyMovement(decimal amount)
    {
        CurrentBalance += amount;
        AvailableBalance += amount;
    }
}
