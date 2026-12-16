// <copyright file="DepreciationRunRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.AssetManagement;

namespace FatturaFacile.Application.AssetManagement.Runs;

/// <summary>The parameters of a depreciation run (Laravel "RunDepreciationDTO").</summary>
/// <param name="PeriodCode">The period: "2026-03" (monthly), "2026-Q1" (quarterly) or "2026" (yearly).</param>
/// <param name="PeriodType">The period type: monthly, quarterly or yearly.</param>
/// <param name="LedgerType">The ledger type or one of its aliases.</param>
/// <param name="SingleAssetId">The only asset to depreciate, or <see langword="null"/> for all.</param>
/// <param name="CategoryId">The category to depreciate (simulations only), or <see langword="null"/> for all.</param>
/// <param name="UnitsProduced">The units produced in the period by asset (units of production).</param>
/// <param name="AutoPostToGl">Whether the charges of the statutory ledger are posted to the general ledger.</param>
public sealed record DepreciationRunRequest(
    string PeriodCode,
    string PeriodType,
    string LedgerType,
    Guid? SingleAssetId,
    Guid? CategoryId,
    IReadOnlyDictionary<Guid, decimal> UnitsProduced,
    bool AutoPostToGl)
{
    /// <summary>Builds the parameters from the fields of a form, with the defaults of Laravel (monthly, statutory, posted).</summary>
    /// <param name="fields">The validated fields.</param>
    /// <returns>The parameters.</returns>
    public static DepreciationRunRequest From(DepreciationRunFields fields)
    {
        ArgumentNullException.ThrowIfNull(fields);
        Dictionary<Guid, decimal> units = [];
        if (fields.UnitsProducedByAssetId.Value is { } sent)
        {
            foreach (var (key, value) in sent)
            {
                if (Guid.TryParse(key, CultureInfo.InvariantCulture, out var asset))
                {
                    units[asset] = value;
                }
            }
        }

        return new DepreciationRunRequest(
            fields.PeriodCode.Value!,
            fields.PeriodType.Value ?? "monthly",
            AssetLedgers.Normalize(fields.LedgerType.Value),
            fields.SingleAssetId.Value,
            fields.CategoryId.Value,
            units,
            fields.AutoPostToGl.Value ?? true);
    }
}
