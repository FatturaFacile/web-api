// <copyright file="CapitalizeAssetCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Assets;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>Capitalizes a registered asset and posts it to the ledger (Laravel "CapitalizeAssetRequest").</summary>
public sealed record CapitalizeAssetCommand : ICommand<ManagedAssetDto>, ITransactionalRequest
{
    /// <summary>Gets the asset.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the cost to capitalize; the acquisition cost when left out or zero.</summary>
    public Optional<decimal?> CapitalizedCost { get; init; }

    /// <summary>Gets the salvage value; the one of the asset when left out.</summary>
    public Optional<decimal?> SalvageValue { get; init; }

    /// <summary>Gets the capitalization date; today when left out.</summary>
    public Optional<DateOnly?> CapitalizationDate { get; init; }

    /// <summary>Gets the in service date, not before the capitalization date.</summary>
    public Optional<DateOnly?> InServiceDate { get; init; }

    /// <summary>Gets the date the depreciation starts.</summary>
    public Optional<DateOnly?> DepreciationStartDate { get; init; }

    /// <summary>Gets the depreciation method.</summary>
    public Optional<string?> DepreciationMethod { get; init; }

    /// <summary>Gets the first period convention.</summary>
    public Optional<string?> ProRataConvention { get; init; }

    /// <summary>Gets the useful life in years (1 to 100).</summary>
    public Optional<int?> UsefulLifeYears { get; init; }

    /// <summary>Gets a value indicating whether the capitalization is posted to the ledger (the default).</summary>
    public Optional<bool?> AutoPostToGl { get; init; }
}
