// <copyright file="InvoiceFiscalAccounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// The ledger accounts of the stamp duty and of the ENASARCO contribution, found by code and created on first use (Laravel
/// "LedgerAccountResolver").
/// </summary>
/// <param name="accounts">The ledger accounts.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class InvoiceFiscalAccounts(IRepository<LedgerAccount> accounts, IUnitOfWork unitOfWork)
{
    /// <summary>The account of the stamp duty owed to the treasury.</summary>
    public const string StampDutyPayableCode = "2240";

    /// <summary>The account of the stamp duty the company bears.</summary>
    public const string StampDutyExpenseCode = "6810";

    /// <summary>The account of the ENASARCO contribution withheld by the principal.</summary>
    public const string EnasarcoExpenseCode = "6470";

    /// <summary>
    /// Creates the accounts the posting of a document needs and that do not exist yet. New accounts are saved at once,
    /// because the posting engine reads the accounts from the store, so call this before the lines of a new document are
    /// tracked.
    /// </summary>
    /// <param name="invoice">The invoice, with its fiscal charges.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the accounts exist.</returns>
    public Task EnsureAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return EnsureCoreAsync(invoice, cancellationToken);
    }

    /// <summary>
    /// Gets the identifier of an account that <see cref="EnsureAsync"/> provides.
    /// </summary>
    /// <param name="code">The account code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifier.</returns>
    /// <exception cref="InvalidOperationException">The account does not exist.</exception>
    public async Task<Guid> RequireAsync(string code, CancellationToken cancellationToken)
    {
        var found = await accounts.ListAsync(a => a.AccountCode == code, cancellationToken).ConfigureAwait(false);
        return found.Count > 0 ? found[0].Id : throw new InvalidOperationException($"The ledger account {code} does not exist.");
    }

    private static LedgerAccount Definition(string code) => code switch
    {
        StampDutyPayableCode => new LedgerAccount(code, "Erario c/imposta di bollo (Stamp duty payable)", LedgerAccountTypes.Liability, NormalBalances.Credit),
        StampDutyExpenseCode => new LedgerAccount(code, "Imposta di bollo (Stamp duty expense)", LedgerAccountTypes.Expense, NormalBalances.Debit),
        _ => new LedgerAccount(code, "Contributi Enasarco (Enasarco contributions)", LedgerAccountTypes.Expense, NormalBalances.Debit),
    };

    private static IEnumerable<string> Needed(Invoice invoice)
    {
        // The same documents the journal poster skips need no account.
        if (invoice.IsProforma || invoice.IsSelfInvoice || invoice.TotalNet + invoice.TotalTax <= 0m)
        {
            yield break;
        }

        if (invoice.EnasarcoEnabled && invoice.EnasarcoAmount > 0m)
        {
            yield return EnasarcoExpenseCode;
        }

        if (invoice.IsCreditNote || !invoice.StampDutyApplied || invoice.StampDutyAmount.GetValueOrDefault() <= 0m)
        {
            yield break;
        }

        yield return StampDutyPayableCode;
        if (!invoice.StampDutyCharged)
        {
            yield return StampDutyExpenseCode;
        }
    }

    private async Task EnsureCoreAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        var created = false;
        foreach (var code in Needed(invoice))
        {
            if (await accounts.AnyAsync(a => a.AccountCode == code, cancellationToken).ConfigureAwait(false))
            {
                continue;
            }

            var account = Definition(code);
            account.SetAccountClass(account.AccountType);
            await accounts.AddAsync(account, cancellationToken).ConfigureAwait(false);
            created = true;
        }

        if (created)
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}
