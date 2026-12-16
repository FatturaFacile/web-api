// <copyright file="DepreciationRunRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.AssetManagement.Runs;

/// <summary>The field rules of the depreciation runs, worded like the Laravel "RunDepreciationRequest".</summary>
public static class DepreciationRunRules
{
    private const decimal MaxMoney = 9_999_999_999_999.99m;
    private const int CodeLimit = 20;
    private const int MaxUnitEntries = 5000;

    /// <summary>Checks the fields of a run or of its simulation.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="fields">The fields.</param>
    public static void Check(ICollection<ValidationFailure> failures, DepreciationRunFields fields)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(fields);
        ContractRules.Text(failures, "period_code", fields.PeriodCode, Presence.Required, CodeLimit);
        ContractRules.OneOf(failures, "period_type", fields.PeriodType, Presence.Optional, AssetLookups.PeriodTypes);
        ContractRules.OneOf(failures, "ledger_type", fields.LedgerType, Presence.Optional, AssetLedgers.Accepted);
        if (fields.UnitsProducedByAssetId.Value is not { } units)
        {
            return;
        }

        if (units.Count > MaxUnitEntries)
        {
            ContractRules.Add(failures, "units_produced_by_asset_id", $"The units produced by asset id field must not have more than {MaxUnitEntries.ToString(CultureInfo.InvariantCulture)} items.");
        }

        foreach (var (key, value) in units)
        {
            AssetRules.DecimalPlaces(failures, $"units_produced_by_asset_id.{key}", new Optional<decimal?>(value), 2, 0m, MaxMoney);
        }
    }

    /// <summary>Checks that the asset and the category of a run belong to the company.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="fields">The fields.</param>
    /// <param name="assets">The assets.</param>
    /// <param name="categories">The categories.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the checks are done.</returns>
    public static Task CheckLookupsAsync(ICollection<ValidationFailure> failures, DepreciationRunFields fields, IRepository<ManagedAsset> assets, IRepository<AssetCategory> categories, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(fields);
        ArgumentNullException.ThrowIfNull(assets);
        ArgumentNullException.ThrowIfNull(categories);
        return CheckLookupsCoreAsync(failures, fields, assets, categories, cancellationToken);
    }

    private static async Task CheckLookupsCoreAsync(ICollection<ValidationFailure> failures, DepreciationRunFields fields, IRepository<ManagedAsset> assets, IRepository<AssetCategory> categories, CancellationToken cancellationToken)
    {
        if (fields.SingleAssetId.Value is { } asset && !await assets.AnyAsync(a => a.Id == asset, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "single_asset_id", "The selected single asset id is invalid.");
        }

        if (fields.CategoryId.Value is { } category && !await categories.AnyAsync(c => c.Id == category, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "category_id", "The selected category id is invalid.");
        }
    }
}
