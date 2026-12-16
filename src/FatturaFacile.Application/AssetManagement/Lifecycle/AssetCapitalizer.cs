// <copyright file="AssetCapitalizer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Books;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>
/// Capitalizes an asset (Laravel "AssetLifecycleService::capitalizeAsset" and "performCapitalization"): the asset takes the cost, the
/// depreciation parameters and the dates, the statutory and tax books are opened and the capitalization is posted to the ledger. The
/// approval workflows are not ported, so every capitalization is applied at once. The caller saves the changes.
/// </summary>
/// <param name="books">The book keeper.</param>
/// <param name="poster">The ledger poster.</param>
/// <param name="clock">The clock.</param>
public sealed class AssetCapitalizer(AssetBookKeeper books, AssetLedgerPoster poster, IDateTimeProvider clock)
{
    /// <summary>Capitalizes the asset.</summary>
    /// <param name="asset">The asset, registered and not locked; it is changed but not saved.</param>
    /// <param name="request">The parameters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the asset, its books and the entry are prepared.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The asset is capitalized, closed or locked.</exception>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The salvage value exceeds the cost.</exception>
    public Task CapitalizeAsync(ManagedAsset asset, CapitalizationRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(asset);
        ArgumentNullException.ThrowIfNull(request);
        return CapitalizeCoreAsync(asset, request, cancellationToken);
    }

    private async Task CapitalizeCoreAsync(ManagedAsset asset, CapitalizationRequest request, CancellationToken cancellationToken)
    {
        if (AssetStatuses.CapitalizedStatuses.Contains(asset.Status, StringComparer.Ordinal) || AssetStatuses.ClosedStatuses.Contains(asset.Status, StringComparer.Ordinal))
        {
            throw AssetManagementErrors.AssetAlreadyCapitalized(asset.AssetNumber, asset.Status);
        }

        if (asset.IsLocked)
        {
            throw AssetManagementErrors.AssetLocked(asset.AssetNumber);
        }

        var cost = AssetFormat.Round2(request.CapitalizedCost > 0m ? request.CapitalizedCost : asset.AcquisitionCost);
        var salvage = AssetFormat.Round2(request.SalvageValue);
        if (salvage > cost)
        {
            throw AssetManagementErrors.SalvageExceedsCapitalizedCost();
        }

        var lifeYears = Math.Max(1, request.UsefulLifeYears ?? asset.UsefulLifeYears);
        var date = request.CapitalizationDate ?? DateOnly.FromDateTime(clock.UtcNow);
        var inService = request.InServiceDate ?? date;
        asset.Status = AssetStatuses.Capitalized;
        asset.CapitalizationDate = date;
        asset.InServiceDate = inService;
        asset.DepreciationStartDate = request.DepreciationStartDate ?? inService;
        asset.ProRataConvention = request.ProRataConvention ?? asset.ProRataConvention;
        asset.CapitalizedCost = cost;
        asset.SalvageValue = salvage;
        asset.DepreciableBase = AssetFormat.Round2(Math.Max(0m, cost - salvage));
        asset.CarryingAmount = cost;
        asset.UsefulLifeYears = lifeYears;
        asset.UsefulLifeMonths = lifeYears * 12;
        asset.DepreciationMethod = request.DepreciationMethod ?? asset.DepreciationMethod;
        asset.ApprovalStatus = string.Equals(asset.ApprovalStatus, "not_required", StringComparison.Ordinal) ? "not_required" : "approved";
        await books.OpenBooksAsync(asset, cancellationToken).ConfigureAwait(false);
        if (request.AutoPostToGl)
        {
            _ = await poster.PostCapitalizationAsync(asset, cancellationToken).ConfigureAwait(false);
        }
    }
}
