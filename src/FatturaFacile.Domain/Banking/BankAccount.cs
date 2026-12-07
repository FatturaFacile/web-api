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
    public string BankName { get; } = CatalogText.Required(bankName, BankNameMaxLength, nameof(bankName));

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

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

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
}
