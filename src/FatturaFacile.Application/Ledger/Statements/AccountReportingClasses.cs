// <copyright file="AccountReportingClasses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// Reads the reporting class of the accounts of the tenant (see <see cref="ReportingClasses"/>): the cash flow statement and the
/// financial ratios group the accounts by it.
/// </summary>
/// <param name="accounts">The account repository.</param>
public sealed class AccountReportingClasses(IRepository<LedgerAccount> accounts)
{
    /// <summary>
    /// Loads the class of every account that has one.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reporting class by account.</returns>
    public async Task<IReadOnlyDictionary<Guid, string>> LoadAsync(CancellationToken cancellationToken)
    {
        var classified = await accounts.ListAsync(a => a.ReportingClass != null, cancellationToken).ConfigureAwait(false);
        return classified.ToDictionary(a => a.Id, a => a.ReportingClass!);
    }
}
