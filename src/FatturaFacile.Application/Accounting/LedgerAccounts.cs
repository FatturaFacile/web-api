// <copyright file="LedgerAccounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Accounting;

/// <summary>
/// Reads the module chart of accounts as the lightweight records the report calculators work on.
/// </summary>
public static class LedgerAccounts
{
    /// <summary>
    /// Loads the accounts visible to the active tenant.
    /// </summary>
    /// <param name="repository">The ledger account repository.</param>
    /// <returns>The accounts.</returns>
    public static IReadOnlyList<LedgerAccountInfo> Load(IRepository<LedgerAccount> repository)
    {
        ArgumentNullException.ThrowIfNull(repository);

        return repository.Query().Where(a => a.DeletedAt == null).ToList().ConvertAll(static a => new LedgerAccountInfo(
            a.Id,
            a.AccountCode,
            a.Name,
            a.AccountType,
            a.NormalBalance));
    }
}
