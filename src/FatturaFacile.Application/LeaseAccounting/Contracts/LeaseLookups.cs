// <copyright file="LeaseLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.LeaseAccounting.Contracts;

/// <summary>Checks that the records a lease refers to exist in the active company.</summary>
/// <param name="contacts">The contacts.</param>
/// <param name="assets">The fixed assets.</param>
/// <param name="accounts">The chart of accounts.</param>
public sealed class LeaseLookups(IRepository<Contact> contacts, IRepository<ManagedAsset> assets, IRepository<LedgerAccount> accounts)
{
    /// <summary>Adds a failure for every reference that does not exist.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task of the check.</returns>
    public Task CheckAsync(ICollection<ValidationFailure> failures, LeaseContractFields body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        return CheckCoreAsync(failures, body, cancellationToken);
    }

    private static void Invalid(ICollection<ValidationFailure> failures, string field) =>
        ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");

    private async Task CheckCoreAsync(ICollection<ValidationFailure> failures, LeaseContractFields body, CancellationToken cancellationToken)
    {
        if (body.LessorContactId.Value is { } contactId && !await contacts.AnyAsync(c => c.Id == contactId, cancellationToken).ConfigureAwait(false))
        {
            Invalid(failures, "lessor_contact_id");
        }

        if (body.FixedAssetId.Value is { } assetId && !await assets.AnyAsync(a => a.Id == assetId, cancellationToken).ConfigureAwait(false))
        {
            Invalid(failures, "fixed_asset_id");
        }

        (string Field, Guid? Id)[] chosen =
        [
            ("rou_asset_account_id", body.RouAssetAccountId.Value),
            ("accumulated_depreciation_account_id", body.AccumulatedDepreciationAccountId.Value),
            ("lease_liability_account_id", body.LeaseLiabilityAccountId.Value),
            ("interest_expense_account_id", body.InterestExpenseAccountId.Value),
            ("depreciation_expense_account_id", body.DepreciationExpenseAccountId.Value),
        ];
        foreach (var (field, id) in chosen)
        {
            if (id is { } accountId && !await accounts.AnyAsync(a => a.Id == accountId, cancellationToken).ConfigureAwait(false))
            {
                Invalid(failures, field);
            }
        }
    }
}
