// <copyright file="RebateAgreementLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.Rebates.Agreements;

/// <summary>
/// The checks of the rebate agreement form that need the database: the unique code and the records the agreement points to.
/// </summary>
/// <param name="agreements">The agreements.</param>
/// <param name="contacts">The customers and suppliers.</param>
/// <param name="contracts">The supplier contracts.</param>
/// <param name="accounts">The ledger accounts.</param>
public sealed class RebateAgreementLookups(
    IRepository<RebateAgreement> agreements,
    IRepository<Contact> contacts,
    IRepository<SupplierContract> contracts,
    IRepository<LedgerAccount> accounts)
{
    /// <summary>Checks the code and the records of the form.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The form.</param>
    /// <param name="ignoredAgreement">The agreement being changed, whose own code is allowed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the checks are done.</returns>
    public Task CheckAsync(ICollection<ValidationFailure> failures, IRebateAgreementBody body, Guid? ignoredAgreement, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        return CheckCoreAsync(failures, body, ignoredAgreement, cancellationToken);
    }

    private async Task CheckCoreAsync(ICollection<ValidationFailure> failures, IRebateAgreementBody body, Guid? ignoredAgreement, CancellationToken cancellationToken)
    {
        if (body.Code.Value is { Length: > 0 and <= RebateAgreement.CodeMaxLength } code
            && await agreements.AnyAsync(a => a.Code == code && a.Id != ignoredAgreement, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "code", $"The code {code} is already used by another agreement.");
        }

        if (body.ContactId.Value is { } contactId && !await contacts.AnyAsync(c => c.Id == contactId, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "contact_id", "The selected contact id is invalid.");
        }

        if (body.SupplierContractId.Value is { } contractId && !await contracts.AnyAsync(c => c.Id == contractId, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "supplier_contract_id", "The selected supplier contract id is invalid.");
        }

        await CheckAccountAsync(failures, "accrual_account_id", body.AccrualAccountId, cancellationToken).ConfigureAwait(false);
        await CheckAccountAsync(failures, "income_account_id", body.IncomeAccountId, cancellationToken).ConfigureAwait(false);
    }

    private async Task CheckAccountAsync(ICollection<ValidationFailure> failures, string field, Optional<Guid?> value, CancellationToken cancellationToken)
    {
        if (value.Value is { } id && !await accounts.AnyAsync(a => a.Id == id, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");
        }
    }
}
