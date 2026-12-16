// <copyright file="CapitalizationRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>The parameters of the capitalization of an asset (Laravel "CapitalizeAssetDTO").</summary>
/// <param name="CapitalizedCost">The cost to capitalize; the acquisition cost of the asset when it is not positive.</param>
/// <param name="SalvageValue">The salvage value.</param>
/// <param name="CapitalizationDate">The capitalization date; today when not given.</param>
/// <param name="InServiceDate">The in service date; the capitalization date when not given.</param>
/// <param name="DepreciationStartDate">The date the depreciation starts; the in service date when not given.</param>
/// <param name="ProRataConvention">The first period convention; the one of the asset when not given.</param>
/// <param name="DepreciationMethod">The depreciation method; the one of the asset when not given.</param>
/// <param name="UsefulLifeYears">The useful life in years; the one of the asset when not given.</param>
/// <param name="AutoPostToGl">Whether the capitalization is posted to the general ledger.</param>
public sealed record CapitalizationRequest(
    decimal CapitalizedCost,
    decimal SalvageValue,
    DateOnly? CapitalizationDate,
    DateOnly? InServiceDate,
    DateOnly? DepreciationStartDate,
    string? ProRataConvention,
    string? DepreciationMethod,
    int? UsefulLifeYears,
    bool AutoPostToGl);
