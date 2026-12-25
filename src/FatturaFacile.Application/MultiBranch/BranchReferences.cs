// <copyright file="BranchReferences.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.MultiBranch;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Checks that the code of a branch is free and that the records it names exist.</summary>
/// <param name="branches">The branches.</param>
/// <param name="activities">The separate activities.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="priceLists">The geographic price lists.</param>
public sealed class BranchReferences(
    IRepository<Branch> branches,
    IRepository<SeparateVatActivityArt36> activities,
    IRepository<Warehouse> warehouses,
    IRepository<BankAccount> bankAccounts,
    IRepository<GeographicRegionalPriceList> priceLists)
{
    /// <summary>Refuses a taken code and unknown references.</summary>
    /// <param name="command">The command.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="RequestValidationException">A check fails.</exception>
    public Task EnsureAsync(SaveBranchCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return EnsureCoreAsync(command, cancellationToken);
    }

    private static void Invalid(Dictionary<string, IReadOnlyList<string>> errors, string field) =>
        errors[field] = [$"The selected {field.Replace('_', ' ')} is invalid."];

    private static async Task ExistsAsync<T>(IRepository<T> repository, Guid? id, string field, Dictionary<string, IReadOnlyList<string>> errors, CancellationToken cancellationToken)
        where T : class, Domain.Primitives.IEntity
    {
        if (id is { } value && await repository.GetByIdAsync(value, cancellationToken).ConfigureAwait(false) is null)
        {
            Invalid(errors, field);
        }
    }

    private async Task EnsureCoreAsync(SaveBranchCommand command, CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        if (command.BranchCode.Value is { } raw)
        {
            var code = raw.Trim().ToUpperInvariant();
            var own = command.Id ?? Guid.Empty;
            if (await branches.AnyAsync(b => b.BranchCode == code && b.Id != own, cancellationToken).ConfigureAwait(false))
            {
                errors["branch_code"] = ["The branch code has already been taken."];
            }
        }

        await ExistsAsync(activities, command.SeparateVatActivityArt36Id.Value, "separate_vat_activity_art36_id", errors, cancellationToken).ConfigureAwait(false);
        await ExistsAsync(warehouses, command.DefaultWarehouseId.Value, "default_warehouse_id", errors, cancellationToken).ConfigureAwait(false);
        await ExistsAsync(bankAccounts, command.BankAccountId.Value, "bank_account_id", errors, cancellationToken).ConfigureAwait(false);
        await ExistsAsync(bankAccounts, command.DefaultBankAccountId.Value, "default_bank_account_id", errors, cancellationToken).ConfigureAwait(false);
        await ExistsAsync(priceLists, command.DefaultGeoPriceListId.Value, "default_geo_price_list_id", errors, cancellationToken).ConfigureAwait(false);

        if (errors.Count > 0)
        {
            throw new RequestValidationException(errors);
        }
    }
}
