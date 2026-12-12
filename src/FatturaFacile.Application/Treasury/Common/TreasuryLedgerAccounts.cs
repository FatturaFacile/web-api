// <copyright file="TreasuryLedgerAccounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.Common;

/// <summary>
/// Finds the ledger accounts a treasury movement posts on (Laravel "TreasuryLedgerAccounts"): the ledger account of a bank account,
/// and the expense or income account of a bank fee or of interest, which the banking preferences ("ledger_defaults") name.
/// </summary>
/// <param name="accounts">The ledger accounts.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="defaults">The default ledger accounts.</param>
public sealed class TreasuryLedgerAccounts(IRepository<LedgerAccount> accounts, IRepository<Tenant> tenants, ITenantProvider tenantProvider, LedgerDefaultAccounts defaults)
{
    private const string BankingGroup = "banking";
    private const string LedgerDefaults = "ledger_defaults";

    /// <summary>
    /// Gets the ledger account of a bank account.
    /// </summary>
    /// <param name="account">The bank account.</param>
    /// <param name="field">The field of the request that names the bank account.</param>
    /// <returns>The ledger account.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The bank account is not linked to a ledger account.</exception>
    public static Guid BankOf(BankAccount account, string field)
    {
        ArgumentNullException.ThrowIfNull(account);
        return account.GlAccountId ?? throw TreasuryErrors.BankAccountNotLinked(account.Iban, field);
    }

    /// <summary>
    /// Gets the preference that holds the ledger account code of a charge type.
    /// </summary>
    /// <param name="movementType">The type: bank fee, interest income or interest expense.</param>
    /// <returns>The name of the preference.</returns>
    public static string SettingOf(string movementType) => movementType switch
    {
        TreasuryMovementTypes.InterestIncome => "interest_income_account_code",
        TreasuryMovementTypes.InterestExpense => "interest_expense_account_code",
        _ => "bank_charges_account_code",
    };

    /// <summary>
    /// Gets the ledger account a charge type posts against the bank: the account the banking preferences name, or for the bank fees the
    /// default bank charges account when none is named.
    /// </summary>
    /// <param name="movementType">The type: bank fee, interest income or interest expense.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ledger account.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The interest account is not named, or the named account is unknown.</exception>
    public Task<Guid> ForChargeAsync(string movementType, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(movementType);
        return ForChargeCoreAsync(movementType, cancellationToken);
    }

    private static string? Code(Tenant? tenant, string setting)
    {
        JsonElement banking = default;
        var found = tenant is not null && tenant.Preferences().TryGetValue(BankingGroup, out banking);
        var ledger = found ? Child(banking, LedgerDefaults) : null;
        var code = ledger is { } defaultsGroup ? Child(defaultsGroup, setting) : null;
        return code is { ValueKind: JsonValueKind.String } text && !string.IsNullOrWhiteSpace(text.GetString()) ? text.GetString() : null;
    }

    private static JsonElement? Child(JsonElement parent, string name) =>
        parent.ValueKind == JsonValueKind.Object && parent.TryGetProperty(name, out var child) ? child : null;

    private async Task<Guid> ForChargeCoreAsync(string movementType, CancellationToken cancellationToken)
    {
        var setting = SettingOf(movementType);
        var tenant = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        if (Code(tenant, setting) is not { } code)
        {
            return string.Equals(movementType, TreasuryMovementTypes.BankFee, StringComparison.Ordinal)
                ? await defaults.BankChargesAsync(cancellationToken).ConfigureAwait(false)
                : throw TreasuryErrors.ChargeAccountNotConfigured(setting);
        }

        var found = await accounts.ListAsync(a => a.AccountCode == code && a.IsActive, cancellationToken).ConfigureAwait(false);
        return found.FirstOrDefault()?.Id ?? throw TreasuryErrors.LedgerAccountUnknown(code);
    }
}
