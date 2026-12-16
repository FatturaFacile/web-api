// <copyright file="ConfigureAssetBookCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Books;

/// <summary>
/// Configures the depreciation parameters and the fiscal regime (Swiss AFC or Italian D.M. 1988) of a parallel book of an asset (Laravel
/// "ConfigureAssetBookRequest"). Only the fields sent change; a rate, a factor or a memorandum value sent as null is cleared.
/// </summary>
public sealed record ConfigureAssetBookCommand : ICommand<AssetBookDto>, ITransactionalRequest
{
    /// <summary>Gets the asset.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the ledger type of the route: statutory, tax, ifrs or management, or the alias civil or fiscal.</summary>
    public string LedgerType { get; init; } = string.Empty;

    /// <summary>Gets the fiscal regime.</summary>
    public Optional<string?> FiscalRegime { get; init; }

    /// <summary>Gets the fiscal rate the book follows.</summary>
    public Optional<Guid?> FiscalRateId { get; init; }

    /// <summary>Gets the depreciation method.</summary>
    public Optional<string?> DepreciationMethod { get; init; }

    /// <summary>Gets the yearly rate in percent (above 0, at most 100, four decimals).</summary>
    public Optional<decimal?> RatePercent { get; init; }

    /// <summary>Gets the useful life in months (1 to 1200).</summary>
    public Optional<int?> UsefulLifeMonths { get; init; }

    /// <summary>Gets the declining balance factor (above 0, at most 10, four decimals).</summary>
    public Optional<decimal?> DecliningBalanceFactor { get; init; }

    /// <summary>Gets the first period convention.</summary>
    public Optional<string?> ProRataConvention { get; init; }

    /// <summary>Gets a value indicating whether a declining balance switches to straight line.</summary>
    public Optional<bool?> SwitchToStraightLine { get; init; }

    /// <summary>Gets a value indicating whether the whole cost is expensed at once.</summary>
    public Optional<bool?> ImmediateExpensing { get; init; }

    /// <summary>Gets a value indicating whether the first year takes half of the yearly rate.</summary>
    public Optional<bool?> FirstYearHalfRate { get; init; }

    /// <summary>Gets the memorandum value (0 to 1000000, two decimals).</summary>
    public Optional<decimal?> ProMemoriaValue { get; init; }
}
