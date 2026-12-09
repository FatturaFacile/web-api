// <copyright file="CodingCatalogue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AiCognitive.Accounting;

/// <summary>
/// Loads the lists of the company the coding model may pick from: the expense accounts, the VAT codes of the country and the cost centers.
/// </summary>
/// <param name="accounts">The accounts of the ledger.</param>
/// <param name="vatCodes">The VAT codes.</param>
/// <param name="costCenters">The cost centers.</param>
/// <param name="queryExecutor">The query executor.</param>
public sealed class CodingCatalogue(
    IRepository<LedgerAccount> accounts,
    IRepository<LedgerVatCode> vatCodes,
    IRepository<CostCenter> costCenters,
    IQueryExecutor queryExecutor)
{
    /// <summary>The most accounts offered to the model.</summary>
    public const int MaxAccounts = 120;

    /// <summary>The most VAT codes offered to the model.</summary>
    public const int MaxVatCodes = 40;

    /// <summary>The most cost centers offered to the model.</summary>
    public const int MaxCostCenters = 40;

    /// <summary>Loads the lists.</summary>
    /// <param name="country">The ISO code of the country of the company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The active expense accounts, the active VAT codes of the country and the active cost centers, each by code.</returns>
    public async Task<(IReadOnlyList<LedgerAccount> Accounts, IReadOnlyList<LedgerVatCode> VatCodes, IReadOnlyList<CostCenter> CostCenters)> LoadAsync(
        string country,
        CancellationToken cancellationToken)
    {
        var chart = await queryExecutor
            .ToListAsync(accounts.Query().Where(a => a.IsActive && a.AccountType == LedgerAccountTypes.Expense).OrderBy(a => a.AccountCode).Take(MaxAccounts), cancellationToken)
            .ConfigureAwait(false);
        var codes = await queryExecutor
            .ToListAsync(vatCodes.Query().Where(c => c.IsActive && c.CountryIso == country).OrderBy(c => c.Code).Take(MaxVatCodes), cancellationToken)
            .ConfigureAwait(false);
        var centers = await queryExecutor
            .ToListAsync(costCenters.Query().Where(c => c.IsActive).OrderBy(c => c.Code).Take(MaxCostCenters), cancellationToken)
            .ConfigureAwait(false);
        return (chart, codes, centers);
    }
}
