// <copyright file="BankLedgerAccountResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Reads the bank accounts of the active company: the link between a bank account and its ledger account is what lets a manual
/// supplier payment, an imported statement and a customer receipt book the cash side in the general ledger.
/// </summary>
/// <param name="accounts">The bank account repository.</param>
public sealed class BankLedgerAccountResolver(IRepository<BankAccount> accounts) : IBankLedgerAccountResolver
{
    /// <inheritdoc/>
    public async Task<BankAccount?> FindByIbanAsync(string? iban, CancellationToken cancellationToken)
    {
        var normalized = IbanChecks.Normalize(iban);
        if (normalized.Length == 0)
        {
            return null;
        }

        var found = await accounts.ListAsync(a => a.Iban == normalized, cancellationToken).ConfigureAwait(false);
        return found.OrderByDescending(static a => a.IsActive).FirstOrDefault();
    }

    /// <inheritdoc/>
    public async Task<Guid?> LedgerAccountOfAsync(Guid? bankAccountId, CancellationToken cancellationToken)
    {
        if (bankAccountId is not { } id)
        {
            return null;
        }

        var account = await accounts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return account?.GlAccountId;
    }

    /// <inheritdoc/>
    public async Task<Guid?> DefaultLedgerAccountAsync(CancellationToken cancellationToken)
    {
        var linked = await accounts.ListAsync(a => a.IsActive && a.GlAccountId != null, cancellationToken).ConfigureAwait(false);
        var chosen = linked.FirstOrDefault(static a => a.IsDefault) ?? (linked.Count == 1 ? linked[0] : null);
        return chosen?.GlAccountId;
    }
}
