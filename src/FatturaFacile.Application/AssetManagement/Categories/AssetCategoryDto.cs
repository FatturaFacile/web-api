// <copyright file="AssetCategoryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.AssetManagement.Categories;

/// <summary>An asset category; the rates are decimal strings (Laravel "AssetCategoryResource").</summary>
public sealed record AssetCategoryDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the parent category.</summary>
    public Guid? ParentId { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the asset type.</summary>
    public string AssetType { get; init; } = string.Empty;

    /// <summary>Gets the depreciation method.</summary>
    public string DepreciationMethod { get; init; } = string.Empty;

    /// <summary>Gets the useful life in years.</summary>
    public int UsefulLifeYears { get; init; }

    /// <summary>Gets the statutory yearly rate in percent.</summary>
    public string StatutoryRatePercent { get; init; } = "0.00";

    /// <summary>Gets the salvage value in percent.</summary>
    public string SalvageValuePercent { get; init; } = "0.00";

    /// <summary>Gets the first year convention.</summary>
    public string ProRataConvention { get; init; } = string.Empty;

    /// <summary>Gets the declining balance factor.</summary>
    public string? DecliningBalanceFactor { get; init; }

    /// <summary>Gets the fiscal depreciation method.</summary>
    public string? FiscalDepreciationMethod { get; init; }

    /// <summary>Gets the fiscal yearly rate in percent.</summary>
    public string? FiscalRatePercent { get; init; }

    /// <summary>Gets the fiscal useful life in years.</summary>
    public int? FiscalUsefulLifeYears { get; init; }

    /// <summary>Gets the fiscal first year convention.</summary>
    public string? FiscalProRataConvention { get; init; }

    /// <summary>Gets the source of the fiscal rate.</summary>
    public string? RateReference { get; init; }

    /// <summary>Gets the code of the asset account.</summary>
    public string GlAssetAccountCode { get; init; } = string.Empty;

    /// <summary>Gets the code of the accumulated depreciation account.</summary>
    public string GlAccumulatedDepreciationCode { get; init; } = string.Empty;

    /// <summary>Gets the code of the depreciation expense account.</summary>
    public string GlDepreciationExpenseCode { get; init; } = string.Empty;

    /// <summary>Gets the code of the impairment account.</summary>
    public string GlImpairmentAccountCode { get; init; } = string.Empty;

    /// <summary>Gets the code of the revaluation reserve account.</summary>
    public string GlRevaluationReserveCode { get; init; } = string.Empty;

    /// <summary>Gets the code of the disposal gain or loss account.</summary>
    public string GlDisposalGainLossCode { get; init; } = string.Empty;

    /// <summary>Gets the code of the disposal loss account.</summary>
    public string? GlDisposalLossCode { get; init; }

    /// <summary>Gets the code of the disposal proceeds account.</summary>
    public string? GlDisposalProceedsCode { get; init; }

    /// <summary>Gets the code of the clearing account.</summary>
    public string GlClearingAccountCode { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the assets depreciate.</summary>
    public bool IsDepreciable { get; init; }

    /// <summary>Gets a value indicating whether the category can be chosen.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the translations of the name.</summary>
    public JsonElement? Translations { get; init; }
}
