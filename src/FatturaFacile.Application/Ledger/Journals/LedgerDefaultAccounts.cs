// <copyright file="LedgerDefaultAccounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// The accounts of a money movement (Laravel "LedgerAccountResolver"): the account configured for the posting role when there is
/// one, else the standard account of the chart, which is created on first use. A new account is saved at once, because the journal
/// reads the chart from the database: callers run inside a transaction.
/// </summary>
/// <param name="roles">The configured default posting accounts.</param>
/// <param name="accounts">The chart of accounts.</param>
/// <param name="bankAccounts">The bank accounts of the company.</param>
/// <param name="tenants">The tenant repository.</param>
/// <param name="tenantProvider">The current tenant.</param>
/// <param name="currency">The accounting currency.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class LedgerDefaultAccounts(
    LedgerPostingAccounts roles,
    IRepository<LedgerAccount> accounts,
    IRepository<BankAccount> bankAccounts,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    AccountingCurrency currency,
    IUnitOfWork unitOfWork)
{
    private const string CustomerType = "customer";
    private const string SupplierType = "supplier";
    private const string BankType = "bank";

    /// <summary>The customer control account: the configured receivables account, else 1100.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account identifier.</returns>
    public Task<Guid> ReceivablesAsync(CancellationToken cancellationToken) =>
        ControlRoleAsync(PostingAccountRoles.Receivables, new Definition("1100", "Accounts Receivable (Crediti v/Clienti)", LedgerAccountTypes.Asset, NormalBalances.Debit, CustomerType), cancellationToken);

    /// <summary>The supplier control account: the configured payables account, else 2000.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account identifier.</returns>
    public Task<Guid> PayablesAsync(CancellationToken cancellationToken) =>
        ControlRoleAsync(PostingAccountRoles.Payables, new Definition("2000", "Accounts Payable (Debiti v/Fornitori)", LedgerAccountTypes.Liability, NormalBalances.Credit, SupplierType), cancellationToken);

    /// <summary>The revenue of a sales line: the configured sales revenue account, else 4000.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account identifier.</returns>
    public Task<Guid> SalesRevenueAsync(CancellationToken cancellationToken) =>
        ControlRoleAsync(PostingAccountRoles.SalesRevenue, new Definition("4000", "Sales Revenue (Ricavi delle Vendite)", LedgerAccountTypes.Revenue, NormalBalances.Credit), cancellationToken);

    /// <summary>Bank charges, 6800.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account identifier.</returns>
    public Task<Guid> BankChargesAsync(CancellationToken cancellationToken) =>
        EnsureAsync(new Definition("6800", "Bank charges (Spese bancarie)", LedgerAccountTypes.Expense, NormalBalances.Debit), cancellationToken);

    /// <summary>The configured rounding account, else 6960.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account identifier.</returns>
    public async Task<Guid> RoundingAsync(CancellationToken cancellationToken) =>
        (await roles.FindAsync(PostingAccountRoles.Rounding, cancellationToken).ConfigureAwait(false))?.Id
        ?? await EnsureAsync(new Definition("6960", "Rounding differences (Arrotondamenti)", LedgerAccountTypes.Expense, NormalBalances.Debit), cancellationToken).ConfigureAwait(false);

    /// <summary>The configured cash discount account, else 4090.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account identifier.</returns>
    public async Task<Guid> CashDiscountReceivedAsync(CancellationToken cancellationToken) =>
        (await roles.FindAsync(PostingAccountRoles.CashDiscountReceived, cancellationToken).ConfigureAwait(false))?.Id
        ?? await EnsureAsync(new Definition("4090", "Cash discounts received (Sconti e abbuoni attivi)", LedgerAccountTypes.Revenue, NormalBalances.Credit), cancellationToken).ConfigureAwait(false);

    /// <summary>Cash, 1000.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account identifier.</returns>
    public Task<Guid> CashAsync(CancellationToken cancellationToken) =>
        EnsureAsync(new Definition("1000", "Cash (Cassa)", LedgerAccountTypes.Asset, NormalBalances.Debit), cancellationToken);

    /// <summary>The configured input VAT account, else 1400.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account identifier.</returns>
    public Task<Guid> InputVatAsync(CancellationToken cancellationToken) =>
        ControlRoleAsync(PostingAccountRoles.InputVat, new Definition("1400", "IVA c/Acquisti (Purchase VAT)", LedgerAccountTypes.Asset, NormalBalances.Debit), cancellationToken);

    /// <summary>The configured output VAT account, else 2200.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account identifier.</returns>
    public Task<Guid> OutputVatAsync(CancellationToken cancellationToken) =>
        ControlRoleAsync(PostingAccountRoles.OutputVat, new Definition("2200", "IVA c/Vendite (Sales Output VAT)", LedgerAccountTypes.Liability, NormalBalances.Credit), cancellationToken);

    /// <summary>The configured purchase expense account, else 6000.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account identifier.</returns>
    public Task<Guid> PurchaseExpenseAsync(CancellationToken cancellationToken) =>
        ControlRoleAsync(PostingAccountRoles.PurchaseExpense, new Definition("6000", "Purchases and services (Acquisti e servizi)", LedgerAccountTypes.Expense, NormalBalances.Debit), cancellationToken);

    /// <summary>Stamp duty expense, 6810.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account identifier.</returns>
    public Task<Guid> StampDutyExpenseAsync(CancellationToken cancellationToken) =>
        ByCodeAsync("6810", "Imposta di bollo (Stamp duty expense)", LedgerAccountTypes.Expense, NormalBalances.Debit, cancellationToken);

    /// <summary>Withholding kept on supplier invoices and owed to the tax authority, 2230.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account identifier.</returns>
    public Task<Guid> WithholdingPayableAsync(CancellationToken cancellationToken) =>
        LiabilityAsync("2230", "Erario c/ritenute da versare (Withholding tax payable)", cancellationToken);

    /// <summary>Contributions kept on supplier invoices and owed to the fund, 2235.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account identifier.</returns>
    public Task<Guid> ContributionsPayableAsync(CancellationToken cancellationToken) =>
        LiabilityAsync("2235", "Debiti v/enti previdenziali (Contributions payable)", cancellationToken);

    /// <summary>The merchandise inventory of the goods movements of procurement, 1200.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account identifier.</returns>
    public Task<Guid> InventoryAsync(CancellationToken cancellationToken) =>
        ByCodeAsync("1200", "Merchandise Inventory Asset", LedgerAccountTypes.Asset, NormalBalances.Debit, cancellationToken);

    /// <summary>The goods receipt / invoice receipt clearing account, 2010.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account identifier.</returns>
    public Task<Guid> GrIrClearingAsync(CancellationToken cancellationToken) =>
        LiabilityAsync("2010", "GR/IR Clearing Account", cancellationToken);

    /// <summary>The liability account with a code, created when the chart lacks it.</summary>
    /// <param name="code">The account code.</param>
    /// <param name="name">The name of a new account.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account identifier.</returns>
    public Task<Guid> LiabilityAsync(string code, string name, CancellationToken cancellationToken) =>
        ByCodeAsync(code, name, LedgerAccountTypes.Liability, NormalBalances.Credit, cancellationToken);

    /// <summary>The account with a code, created when the chart lacks it (Laravel "firstOrCreate" on the account code).</summary>
    /// <param name="code">The account code.</param>
    /// <param name="name">The name of a new account.</param>
    /// <param name="accountType">The type of a new account.</param>
    /// <param name="normalBalance">The normal balance of a new account.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account identifier.</returns>
    public Task<Guid> ByCodeAsync(string code, string name, string accountType, string normalBalance, CancellationToken cancellationToken) =>
        EnsureAsync(new Definition(code, name, accountType, normalBalance), cancellationToken);

    /// <summary>
    /// The ledger account of a bank movement: the active bank account with the IBAN, else the account code mapped to that IBAN in
    /// the preference "accounting.bank_accounts", else the bank account in that currency, else the default one, else 1020.
    /// </summary>
    /// <param name="documentCurrency">The currency of the movement.</param>
    /// <param name="iban">The IBAN of the movement, if known.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account identifier.</returns>
    public async Task<Guid> BankAsync(string documentCurrency, string? iban, CancellationToken cancellationToken)
    {
        var linked = (await bankAccounts.ListAsync(a => a.IsActive && a.GlAccountId != null, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(static a => a.IsDefault)
            .ToList();
        var normalized = IbanChecks.Normalize(iban);
        var chosen = normalized.Length == 0 ? null : linked.FirstOrDefault(a => string.Equals(a.Iban, normalized, StringComparison.Ordinal));
        if (chosen is null && normalized.Length > 0 && await MappedCodeAsync(normalized, cancellationToken).ConfigureAwait(false) is { } code)
        {
            return await EnsureAsync(new Definition(code, "Bank " + normalized, LedgerAccountTypes.Asset, NormalBalances.Debit, BankType), cancellationToken).ConfigureAwait(false);
        }

        chosen ??= linked.FirstOrDefault(a => string.Equals(a.Currency, documentCurrency, StringComparison.OrdinalIgnoreCase)) ?? linked.FirstOrDefault();
        return chosen?.GlAccountId is { } glAccountId && await accounts.AnyAsync(a => a.Id == glAccountId, cancellationToken).ConfigureAwait(false)
            ? glAccountId
            : await EnsureAsync(new Definition("1020", "Bank (Banca c/c)", LedgerAccountTypes.Asset, NormalBalances.Debit, BankType), cancellationToken).ConfigureAwait(false);
    }

    private static string? MappedCode(Tenant tenant, string iban) =>
        tenant.Preferences().TryGetValue("accounting", out var accounting) && ObjectOf(accounting, "bank_accounts") is { } mapping
            ? CodeOf(mapping, iban)
            : null;

    private static JsonElement? ObjectOf(JsonElement parent, string name) =>
        parent.ValueKind == JsonValueKind.Object && parent.TryGetProperty(name, out var child) && child.ValueKind == JsonValueKind.Object
            ? child
            : null;

    private static string? CodeOf(JsonElement mapping, string iban)
    {
        using var entries = mapping.EnumerateObject();
        foreach (var entry in entries)
        {
            if (entry.Value.ValueKind == JsonValueKind.String && string.Equals(IbanChecks.Normalize(entry.Name), iban, StringComparison.Ordinal))
            {
                var code = entry.Value.GetString();
                return string.IsNullOrEmpty(code) ? null : code;
            }
        }

        return null;
    }

    private async Task<string?> MappedCodeAsync(string iban, CancellationToken cancellationToken)
    {
        var tenant = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return tenant is null ? null : MappedCode(tenant, iban);
    }

    private async Task<Guid> ControlRoleAsync(string role, Definition fallback, CancellationToken cancellationToken)
    {
        if (await roles.FindAsync(role, cancellationToken).ConfigureAwait(false) is not { } configured)
        {
            return await EnsureAsync(fallback, cancellationToken).ConfigureAwait(false);
        }

        // A configured control account is flagged as the default ones are, so open items and partner balances work on it.
        if (fallback.Reconciliation is { } type
            && (!configured.IsReconciliationAccount || !string.Equals(configured.ReconciliationType, type, StringComparison.Ordinal))
            && await accounts.GetByIdAsync(configured.Id, cancellationToken).ConfigureAwait(false) is { } tracked)
        {
            tracked.SetReconciliation(isReconciliation: true, type);
        }

        return configured.Id;
    }

    private async Task<Guid> EnsureAsync(Definition definition, CancellationToken cancellationToken)
    {
        var code = definition.Code;
        var found = await accounts.ListAsync(a => a.AccountCode == code, cancellationToken).ConfigureAwait(false);
        if (found.Count > 0)
        {
            return found[0].Id;
        }

        var account = new LedgerAccount(code, definition.Name, definition.AccountType, definition.NormalBalance);
        account.SetAccountClass(definition.AccountType);
        account.SetCurrency(await currency.CodeAsync(cancellationToken).ConfigureAwait(false));
        if (definition.Reconciliation is { } reconciliation)
        {
            account.SetReconciliation(isReconciliation: true, reconciliation);
        }

        await accounts.AddAsync(account, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return account.Id;
    }

    private sealed record Definition(string Code, string Name, string AccountType, string NormalBalance, string? Reconciliation = null);
}
