// <copyright file="BankAccountLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Treasury.Iban;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.Treasury.BankAccounts;

/// <summary>
/// The checks of the bank account form that need the database: the IBAN is unique in the company and the ledger account exists.
/// </summary>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="ledgerAccounts">The ledger accounts.</param>
public sealed class BankAccountLookups(IRepository<BankAccount> bankAccounts, IRepository<LedgerAccount> ledgerAccounts)
{
    /// <summary>
    /// Checks the form against the database.
    /// </summary>
    /// <param name="failures">The failures to add to.</param>
    /// <param name="body">The form.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the checks are done.</returns>
    public Task CheckAsync(ICollection<ValidationFailure> failures, IBankAccountBody body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        return CheckCoreAsync(failures, body, cancellationToken);
    }

    private async Task CheckCoreAsync(ICollection<ValidationFailure> failures, IBankAccountBody body, CancellationToken cancellationToken)
    {
        if (body.Iban.Value is { Length: > 0 } iban && IbanDiagnosis.IsValid(iban))
        {
            var normalized = IbanDiagnosis.Normalize(iban);
            if (await bankAccounts.AnyAsync(a => a.Iban == normalized, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "iban", "The iban has already been taken.");
            }
        }

        if (body.GlAccountId.Value is { } glAccountId && !await ledgerAccounts.AnyAsync(a => a.Id == glAccountId, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "gl_account_id", "The selected gl account id is invalid.");
        }
    }
}
