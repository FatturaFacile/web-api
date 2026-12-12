// <copyright file="BankAccountRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Application.Treasury.Iban;
using FatturaFacile.Domain.Banking;
using FluentValidation.Results;

namespace FatturaFacile.Application.Treasury.BankAccounts;

/// <summary>
/// The shape rules of the bank account form, worded like the Laravel "StoreBankAccountRequest" (the rules that need the database are in
/// <see cref="BankAccountLookups"/>).
/// </summary>
public static class BankAccountRules
{
    /// <summary>The longest bank name or branch name of the form.</summary>
    public const int NameMaxLength = 150;

    /// <summary>The longest account number.</summary>
    public const int AccountNumberMaxLength = 50;

    private const decimal MaxTolerance = 1000m;

    /// <summary>The preferred pain.001 versions.</summary>
    private static readonly string[] PainVersions = ["03", "09"];

    /// <summary>
    /// Checks the form.
    /// </summary>
    /// <param name="failures">The failures to add to.</param>
    /// <param name="body">The form.</param>
    /// <param name="creating">Whether the account is being opened (the IBAN, the currency are required) or changed (they are prohibited).</param>
    public static void Check(ICollection<ValidationFailure> failures, IBankAccountBody body, bool creating)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        var presence = creating ? Presence.Required : Presence.RequiredWhenSent;
        ContractRules.Text(failures, "bank_name", body.BankName, presence, NameMaxLength);
        ContractRules.Text(failures, "branch_name", body.BranchName, Presence.Optional, NameMaxLength);
        ContractRules.Text(failures, "account_number", body.AccountNumber, Presence.Optional, AccountNumberMaxLength);
        Pattern(failures, "bic_swift", body.BicSwift, BankAccountPatterns.IsBic);
        Pattern(failures, "qr_iban", body.QrIban, BankAccountPatterns.IsQrIban);
        Pattern(failures, "qr_iid", body.QrIid, BankAccountPatterns.IsQrIid);
        Pattern(failures, "besr_id", body.BesrId, BankAccountPatterns.IsBesrId);
        if (body.PreferredPainVersion.Value is not null)
        {
            ContractRules.OneOf(failures, "preferred_pain_version", body.PreferredPainVersion, Presence.Optional, PainVersions);
        }

        ContractRules.Amount(failures, "reconciliation_tolerance", body.ReconciliationTolerance, Presence.Optional, min: 0m, max: MaxTolerance);
        TreasuryRules.TwoDecimals(failures, "reconciliation_tolerance", body.ReconciliationTolerance);
        ContractRules.Amount(failures, "reconciliation_max_fee", body.ReconciliationMaxFee, Presence.Optional, min: 0m, max: MaxTolerance);
        TreasuryRules.TwoDecimals(failures, "reconciliation_max_fee", body.ReconciliationMaxFee);
        ContractRules.Amount(failures, "overdraft_limit", body.OverdraftLimit, Presence.Optional, min: 0m, max: null);
        TreasuryRules.TwoDecimals(failures, "overdraft_limit", body.OverdraftLimit);
        ContractRules.Amount(failures, "credit_line_limit", body.CreditLineLimit, Presence.Optional, min: 0m, max: null);
        TreasuryRules.TwoDecimals(failures, "credit_line_limit", body.CreditLineLimit);
        if (body.AccountType.Value is not null)
        {
            ContractRules.OneOf(failures, "account_type", body.AccountType, Presence.Optional, BankAccountTypes.All);
        }

        if (creating)
        {
            CheckIban(failures, body.Iban);
            CheckCurrency(failures, body.Currency);
            TreasuryRules.TwoDecimals(failures, "opening_balance", body.OpeningBalance);
            return;
        }

        Prohibited(failures, "iban", body.Iban.HasValue);
        Prohibited(failures, "currency", body.Currency.HasValue);
        Prohibited(failures, "opening_balance", body.OpeningBalance.HasValue);
    }

    private static void Prohibited(ICollection<ValidationFailure> failures, string field, bool sent)
    {
        if (sent)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field is prohibited.");
        }
    }

    private static void Pattern(ICollection<ValidationFailure> failures, string field, Optional<string?> value, Func<string, bool> matches)
    {
        if (value.Value is { } text && !matches(text))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field format is invalid.");
        }
    }

    private static void CheckIban(ICollection<ValidationFailure> failures, Optional<string?> value)
    {
        ContractRules.Text(failures, "iban", value, Presence.Required, BankAccount.IbanMaxLength + 10);
        if (value.Value is not { Length: > 0 } text)
        {
            return;
        }

        var normalized = IbanDiagnosis.Normalize(text);
        if (normalized.Length > BankAccount.IbanMaxLength)
        {
            ContractRules.Add(failures, "iban", $"The iban field must not be greater than {BankAccount.IbanMaxLength.ToString(CultureInfo.InvariantCulture)} characters.");
        }
        else if (!IbanDiagnosis.IsValid(normalized))
        {
            ContractRules.Add(failures, "iban", "This is not a valid IBAN.");
        }
    }

    private static void CheckCurrency(ICollection<ValidationFailure> failures, Optional<string?> value)
    {
        ContractRules.Text(failures, "currency", value, Presence.Required, 64);
        if (value.Value is { Length: > 0 } text && !BankAccountPatterns.IsCurrency(text))
        {
            ContractRules.Add(failures, "currency", text.Length == 3 ? "The currency field must only contain letters." : "The currency field must be 3 characters.");
        }
    }
}
