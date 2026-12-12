// <copyright file="TreasuryErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Treasury.Common;

/// <summary>
/// The business errors of the treasury module, worded like the Laravel "TreasuryOperationException" messages.
/// </summary>
public static class TreasuryErrors
{
    /// <summary>The code of the missing bank account.</summary>
    public const string BankAccountNotFoundCode = "treasury_bank_account_not_found";

    /// <summary>The code of a transfer between an account and itself.</summary>
    public const string TransferSameAccountCode = "treasury_transfer_same_account";

    /// <summary>The code of a transfer between accounts in two currencies.</summary>
    public const string TransferCurrencyCode = "treasury_transfer_currency_mismatch";

    /// <summary>The code of a transfer with an inactive account.</summary>
    public const string TransferAccountsInactiveCode = "treasury_transfer_accounts_inactive";

    /// <summary>The code of a movement account without a ledger account.</summary>
    public const string BankAccountNotLinkedCode = "treasury_bank_account_not_linked";

    /// <summary>The code of a movement of a closed account.</summary>
    public const string BankAccountInactiveCode = "treasury_bank_account_inactive";

    /// <summary>The code of a charge whose ledger account is not configured.</summary>
    public const string ChargeAccountNotConfiguredCode = "treasury_charge_account_not_configured";

    /// <summary>The code of a balance history over more than a year.</summary>
    public const string BalancePeriodCode = "treasury_balance_period_too_long";

    /// <summary>The code of a configured ledger account that does not exist.</summary>
    public const string LedgerAccountUnknownCode = "treasury_ledger_account_unknown";

    /// <summary>
    /// The bank account does not exist.
    /// </summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException BankAccountNotFound() => new(BankAccountNotFoundCode, "The bank account does not exist.", parameters: null);

    /// <summary>
    /// A transfer names the same bank account twice.
    /// </summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException TransferSameAccount() =>
        new(TransferSameAccountCode, "to_bank_account_id", "The two bank accounts of a transfer must differ.");

    /// <summary>
    /// A transfer moves money between two currencies.
    /// </summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException TransferCurrency() =>
        new(TransferCurrencyCode, "to_bank_account_id", "An internal transfer moves money between accounts in the same currency.");

    /// <summary>
    /// A transfer names an account that is closed or missing.
    /// </summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException TransferAccountsInactive() =>
        new(TransferAccountsInactiveCode, "to_bank_account_id", "Both bank accounts must be active accounts of the company.");

    /// <summary>
    /// A bank account is not linked to a ledger account, so a movement cannot be posted.
    /// </summary>
    /// <param name="iban">The IBAN of the account.</param>
    /// <param name="field">The field of the request.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException BankAccountNotLinked(string iban, string field) =>
        new(BankAccountNotLinkedCode, field, $"The bank account {iban} is not linked to a ledger account.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["iban"] = iban });

    /// <summary>
    /// A charge is booked on a closed bank account.
    /// </summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException BankAccountInactive() =>
        new(BankAccountInactiveCode, "bank_account_id", "The bank account is not active.");

    /// <summary>
    /// The ledger account of a charge type is not set in the banking preferences.
    /// </summary>
    /// <param name="setting">The preference that holds the account code.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ChargeAccountNotConfigured(string setting) =>
        new(ChargeAccountNotConfiguredCode, "movement_type", $"Set the ledger account \"{setting}\" in the banking preferences first.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["setting"] = setting });

    /// <summary>
    /// The ledger account code of the banking preferences does not exist or is not active.
    /// </summary>
    /// <param name="code">The code.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException LedgerAccountUnknown(string code) =>
        new(LedgerAccountUnknownCode, "movement_type", $"The ledger account {code} does not exist or is not active.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = code });

    /// <summary>
    /// A balance history asks for a year or more.
    /// </summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException BalancePeriodTooLong() =>
        new(BalancePeriodCode, "to_date", "The period is at most one year.");
}
