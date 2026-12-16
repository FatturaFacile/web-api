// <copyright file="CategoryFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Categories;

/// <summary>The fields shared by the creation and the change of an asset category (Laravel "StoreAssetCategoryRequest").</summary>
public abstract record CategoryFields
{
    /// <summary>Gets the code (up to 60 characters, unique per company).</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name (up to 150 characters).</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the parent category.</summary>
    public Optional<Guid?> ParentId { get; init; }

    /// <summary>Gets the asset type.</summary>
    public Optional<string?> AssetType { get; init; }

    /// <summary>Gets the depreciation method.</summary>
    public Optional<string?> DepreciationMethod { get; init; }

    /// <summary>Gets the useful life in years (1 to 100).</summary>
    public Optional<int?> UsefulLifeYears { get; init; }

    /// <summary>Gets the statutory yearly rate in percent (0 to 100).</summary>
    public Optional<decimal?> StatutoryRatePercent { get; init; }

    /// <summary>Gets the salvage value in percent (0 to 100).</summary>
    public Optional<decimal?> SalvageValuePercent { get; init; }

    /// <summary>Gets the first year convention.</summary>
    public Optional<string?> ProRataConvention { get; init; }

    /// <summary>Gets the declining balance factor (above 0, up to 10).</summary>
    public Optional<decimal?> DecliningBalanceFactor { get; init; }

    /// <summary>Gets the fiscal depreciation method.</summary>
    public Optional<string?> FiscalDepreciationMethod { get; init; }

    /// <summary>Gets the fiscal yearly rate in percent (above 0, up to 100).</summary>
    public Optional<decimal?> FiscalRatePercent { get; init; }

    /// <summary>Gets the fiscal useful life in years (1 to 100).</summary>
    public Optional<int?> FiscalUsefulLifeYears { get; init; }

    /// <summary>Gets the fiscal first year convention.</summary>
    public Optional<string?> FiscalProRataConvention { get; init; }

    /// <summary>Gets the source of the fiscal rate (up to 500 characters).</summary>
    public Optional<string?> RateReference { get; init; }

    /// <summary>Gets the code of the asset account.</summary>
    public Optional<string?> GlAssetAccountCode { get; init; }

    /// <summary>Gets the code of the accumulated depreciation account.</summary>
    public Optional<string?> GlAccumulatedDepreciationCode { get; init; }

    /// <summary>Gets the code of the depreciation expense account.</summary>
    public Optional<string?> GlDepreciationExpenseCode { get; init; }

    /// <summary>Gets the code of the impairment account.</summary>
    public Optional<string?> GlImpairmentAccountCode { get; init; }

    /// <summary>Gets the code of the revaluation reserve account.</summary>
    public Optional<string?> GlRevaluationReserveCode { get; init; }

    /// <summary>Gets the code of the disposal gain or loss account.</summary>
    public Optional<string?> GlDisposalGainLossCode { get; init; }

    /// <summary>Gets the code of the disposal loss account.</summary>
    public Optional<string?> GlDisposalLossCode { get; init; }

    /// <summary>Gets the code of the disposal proceeds account.</summary>
    public Optional<string?> GlDisposalProceedsCode { get; init; }

    /// <summary>Gets the code of the clearing account.</summary>
    public Optional<string?> GlClearingAccountCode { get; init; }

    /// <summary>Gets a value indicating whether the assets depreciate.</summary>
    public Optional<bool?> IsDepreciable { get; init; }

    /// <summary>Gets a value indicating whether the category can be chosen.</summary>
    public Optional<bool?> IsActive { get; init; }
}
