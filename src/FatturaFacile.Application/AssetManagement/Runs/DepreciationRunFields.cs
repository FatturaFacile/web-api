// <copyright file="DepreciationRunFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Runs;

/// <summary>The fields of a depreciation run and of its simulation (Laravel "RunDepreciationRequest").</summary>
public abstract record DepreciationRunFields
{
    /// <summary>Gets the period: "2026-03" (monthly), "2026-Q1" (quarterly) or "2026" (yearly), up to 20 characters.</summary>
    public Optional<string?> PeriodCode { get; init; }

    /// <summary>Gets the period type: monthly (the default), quarterly or yearly.</summary>
    public Optional<string?> PeriodType { get; init; }

    /// <summary>Gets the ledger type: statutory (the default), tax, ifrs or management, or the alias civil or fiscal.</summary>
    public Optional<string?> LedgerType { get; init; }

    /// <summary>Gets the only asset to depreciate.</summary>
    public Optional<Guid?> SingleAssetId { get; init; }

    /// <summary>Gets the category to depreciate (the simulation only).</summary>
    public Optional<Guid?> CategoryId { get; init; }

    /// <summary>Gets the units produced in the period by asset, for the units of production method (up to 5000 assets).</summary>
    public Optional<IReadOnlyDictionary<string, decimal>?> UnitsProducedByAssetId { get; init; }

    /// <summary>Gets a value indicating whether the charges are posted to the general ledger (the default, statutory ledger only).</summary>
    public Optional<bool?> AutoPostToGl { get; init; }
}
