// <copyright file="AssetBulkSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Fixed assets, export and audit only.</summary>
/// <param name="repository">The assets.</param>
/// <param name="executor">The query executor.</param>
/// <param name="tenant">The tenant.</param>
public sealed class AssetBulkSource(IRepository<ManagedAsset> repository, IQueryExecutor executor, ITenantProvider tenant)
    : BulkReadSource<ManagedAsset>(repository, executor, tenant)
{
    /// <inheritdoc/>
    public override IReadOnlyList<string> Entities { get; } = ["assets"];

    /// <inheritdoc/>
    protected override IReadOnlyDictionary<string, string?> Read(ManagedAsset record)
    {
        ArgumentNullException.ThrowIfNull(record);
        return new Dictionary<string, string?>(StringComparer.Ordinal)
        {
            ["asset_number"] = record.AssetNumber,
            ["name"] = record.Name,
            ["serial_number"] = record.SerialNumber,
            ["status"] = record.Status,
            ["acquisition_date"] = BulkTextFormat.Date(record.AcquisitionDate),
            ["currency"] = record.Currency,
            ["acquisition_cost"] = BulkTextFormat.Number(record.AcquisitionCost),
            ["carrying_amount"] = BulkTextFormat.Number(record.CarryingAmount),
            ["useful_life_years"] = record.UsefulLifeYears.ToString(CultureInfo.InvariantCulture),
        };
    }
}
