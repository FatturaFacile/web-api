// <copyright file="CurrencyUsageChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Currencies.Settings;

/// <summary>
/// Tells which currencies of the company still carry open items or balances (Laravel "CurrencyUsageChecker"): open receivables and
/// payables, and active bank accounts and cash registers with a balance. Such a currency cannot be deactivated.
/// </summary>
/// <param name="customerItems">The customer subledger items.</param>
/// <param name="supplierItems">The supplier subledger items.</param>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="cashRegisters">The cash registers.</param>
public sealed class CurrencyUsageChecker(
    IRepository<CustomerSubledgerItem> customerItems,
    IRepository<SupplierSubledgerItem> supplierItems,
    IRepository<BankAccount> bankAccounts,
    IRepository<CashRegister> cashRegisters)
{
    private static readonly string[] OpenStatuses = [SubledgerStatuses.Open, SubledgerStatuses.Partial];

    /// <summary>Gets the currencies among the given ones that are still in use.</summary>
    /// <param name="currencies">The currencies, upper case.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The currencies in use, in the order given.</returns>
    public Task<IReadOnlyList<string>> InUseAsync(IReadOnlyList<string> currencies, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(currencies);
        return currencies.Count == 0 ? Task.FromResult<IReadOnlyList<string>>([]) : InUseCoreAsync(currencies, cancellationToken);
    }

    private async Task<IReadOnlyList<string>> InUseCoreAsync(IReadOnlyList<string> currencies, CancellationToken cancellationToken)
    {
        var used = new HashSet<string>(StringComparer.Ordinal);
        var customers = await customerItems.ListAsync(i => currencies.Contains(i.Currency) && OpenStatuses.Contains(i.Status) && i.OpenAmount != 0m, cancellationToken).ConfigureAwait(false);
        var suppliers = await supplierItems.ListAsync(i => currencies.Contains(i.Currency) && OpenStatuses.Contains(i.Status) && i.OpenAmount != 0m, cancellationToken).ConfigureAwait(false);
        var banks = await bankAccounts.ListAsync(a => a.IsActive && currencies.Contains(a.Currency) && a.CurrentBalance != 0m, cancellationToken).ConfigureAwait(false);
        var registers = await cashRegisters.ListAsync(r => r.IsActive && currencies.Contains(r.Currency) && r.CurrentBalance != 0m, cancellationToken).ConfigureAwait(false);
        used.UnionWith(customers.Select(i => i.Currency));
        used.UnionWith(suppliers.Select(i => i.Currency));
        used.UnionWith(banks.Select(a => a.Currency));
        used.UnionWith(registers.Select(r => r.Currency));
        return [.. currencies.Where(used.Contains)];
    }
}
