// <copyright file="CategoryRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.AssetManagement.Categories;

/// <summary>The rules of an asset category (Laravel "StoreAssetCategoryRequest" and "AssetCatalogController").</summary>
public static class CategoryRules
{
    /// <summary>Checks the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="presence">Whether the code and the name must be sent (creation) or only filled when sent (change).</param>
    public static void Check(ICollection<ValidationFailure> failures, CategoryFields body, Presence presence)
    {
        ArgumentNullException.ThrowIfNull(body);
        ContractRules.Text(failures, "code", body.Code, presence, 60);
        ContractRules.Text(failures, "name", body.Name, presence, 150);
        ContractRules.OneOf(failures, "asset_type", body.AssetType, Presence.Optional, AssetLookups.AssetTypes);
        ContractRules.OneOf(failures, "depreciation_method", body.DepreciationMethod, Presence.Optional, AssetLookups.DepreciationMethods);
        ClmValidation.Whole(failures, "useful_life_years", body.UsefulLifeYears, Presence.Optional, 1, 100);
        AssetRules.DecimalPlaces(failures, "statutory_rate_percent", body.StatutoryRatePercent, 2, 0m, 100m);
        AssetRules.DecimalPlaces(failures, "salvage_value_percent", body.SalvageValuePercent, 2, 0m, 100m);
        ContractRules.OneOf(failures, "pro_rata_convention", body.ProRataConvention, Presence.Optional, AssetLookups.ProRataConventions);
        AssetRules.DecimalPlaces(failures, "declining_balance_factor", body.DecliningBalanceFactor, 4, 0m, 10m, minExclusive: true);
        ContractRules.OneOf(failures, "fiscal_depreciation_method", body.FiscalDepreciationMethod, Presence.Optional, AssetLookups.DepreciationMethods);
        AssetRules.DecimalPlaces(failures, "fiscal_rate_percent", body.FiscalRatePercent, 4, 0m, 100m, minExclusive: true);
        ClmValidation.Whole(failures, "fiscal_useful_life_years", body.FiscalUsefulLifeYears, Presence.Optional, 1, 100);
        ContractRules.OneOf(failures, "fiscal_pro_rata_convention", body.FiscalProRataConvention, Presence.Optional, AssetLookups.ProRataConventions);
        ContractRules.Text(failures, "rate_reference", body.RateReference, Presence.Optional, 500);
        AssetRules.AccountCode(failures, "gl_asset_account_code", body.GlAssetAccountCode);
        AssetRules.AccountCode(failures, "gl_accumulated_depreciation_code", body.GlAccumulatedDepreciationCode);
        AssetRules.AccountCode(failures, "gl_depreciation_expense_code", body.GlDepreciationExpenseCode);
        AssetRules.AccountCode(failures, "gl_impairment_account_code", body.GlImpairmentAccountCode);
        AssetRules.AccountCode(failures, "gl_revaluation_reserve_code", body.GlRevaluationReserveCode);
        AssetRules.AccountCode(failures, "gl_disposal_gain_loss_code", body.GlDisposalGainLossCode);
        AssetRules.AccountCode(failures, "gl_disposal_loss_code", body.GlDisposalLossCode);
        AssetRules.AccountCode(failures, "gl_disposal_proceeds_code", body.GlDisposalProceedsCode);
        AssetRules.AccountCode(failures, "gl_clearing_account_code", body.GlClearingAccountCode);
    }

    /// <summary>Checks the code and the parent against the categories of the company.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="self">The category being changed, or <see cref="Guid.Empty"/>.</param>
    /// <param name="categories">The categories.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the lookups are done.</returns>
    public static Task CheckLookupsAsync(ICollection<ValidationFailure> failures, CategoryFields body, Guid self, IRepository<AssetCategory> categories, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        ArgumentNullException.ThrowIfNull(categories);
        return CheckLookupsCoreAsync(failures, body, self, categories, cancellationToken);
    }

    /// <summary>Copies the fields sent to a category; a field left out keeps its value (or the default of a new category).</summary>
    /// <param name="category">The category.</param>
    /// <param name="body">The fields.</param>
    public static void Apply(AssetCategory category, CategoryFields body)
    {
        ArgumentNullException.ThrowIfNull(category);
        ArgumentNullException.ThrowIfNull(body);
        category.Code = body.Code.Value ?? category.Code;
        category.Name = body.Name.Value ?? category.Name;
        category.AssetType = body.AssetType.Value ?? category.AssetType;
        category.DepreciationMethod = body.DepreciationMethod.Value ?? category.DepreciationMethod;
        if (body.UsefulLifeYears.Value is { } years)
        {
            category.UsefulLifeYears = years;
            category.UsefulLifeMonths = years * 12;
        }

        category.StatutoryRatePercent = body.StatutoryRatePercent.Value ?? category.StatutoryRatePercent;
        category.SalvageValuePercent = body.SalvageValuePercent.Value ?? category.SalvageValuePercent;
        category.ProRataConvention = body.ProRataConvention.Value ?? category.ProRataConvention;
        category.GlAssetAccountCode = body.GlAssetAccountCode.Value ?? category.GlAssetAccountCode;
        category.GlAccumulatedDepreciationCode = body.GlAccumulatedDepreciationCode.Value ?? category.GlAccumulatedDepreciationCode;
        category.GlDepreciationExpenseCode = body.GlDepreciationExpenseCode.Value ?? category.GlDepreciationExpenseCode;
        category.GlImpairmentAccountCode = body.GlImpairmentAccountCode.Value ?? category.GlImpairmentAccountCode;
        category.GlRevaluationReserveCode = body.GlRevaluationReserveCode.Value ?? category.GlRevaluationReserveCode;
        category.GlDisposalGainLossCode = body.GlDisposalGainLossCode.Value ?? category.GlDisposalGainLossCode;
        category.GlClearingAccountCode = body.GlClearingAccountCode.Value ?? category.GlClearingAccountCode;
        category.IsDepreciable = body.IsDepreciable.Value ?? category.IsDepreciable;
        category.IsActive = body.IsActive.Value ?? category.IsActive;

        // The nullable columns take what is sent, null included.
        category.ParentId = body.ParentId.Or(category.ParentId);
        category.DecliningBalanceFactor = body.DecliningBalanceFactor.Or(category.DecliningBalanceFactor);
        category.FiscalDepreciationMethod = body.FiscalDepreciationMethod.Or(category.FiscalDepreciationMethod);
        category.FiscalRatePercent = body.FiscalRatePercent.Or(category.FiscalRatePercent);
        category.FiscalUsefulLifeYears = body.FiscalUsefulLifeYears.Or(category.FiscalUsefulLifeYears);
        category.FiscalProRataConvention = body.FiscalProRataConvention.Or(category.FiscalProRataConvention);
        category.RateReference = body.RateReference.Or(category.RateReference);
        category.GlDisposalLossCode = body.GlDisposalLossCode.Or(category.GlDisposalLossCode);
        category.GlDisposalProceedsCode = body.GlDisposalProceedsCode.Or(category.GlDisposalProceedsCode);
    }

    private static async Task CheckLookupsCoreAsync(ICollection<ValidationFailure> failures, CategoryFields body, Guid self, IRepository<AssetCategory> categories, CancellationToken cancellationToken)
    {
        if (body.Code.Value is { Length: > 0 and <= 60 } code && await categories.AnyAsync(c => c.Code == code && c.Id != self, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "code", "The code has already been taken.");
        }

        if (body.ParentId.Value is { } parent && parent != self && !await categories.AnyAsync(c => c.Id == parent, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "parent_id", "The selected parent id is invalid.");
        }
    }
}
