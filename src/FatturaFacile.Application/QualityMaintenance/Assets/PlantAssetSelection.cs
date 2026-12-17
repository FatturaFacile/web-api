// <copyright file="PlantAssetSelection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.QualityMaintenance.Assets;

/// <summary>Selects the plant assets; an asset without profile matches the default values.</summary>
/// <param name="assets">The assets.</param>
/// <param name="profiles">The profiles.</param>
public sealed class PlantAssetSelection(IRepository<ManagedAsset> assets, IRepository<QmcPlantAssetProfile> profiles)
{
    /// <summary>Gets the grid columns.</summary>
    public static GridColumnMap<ManagedAsset> Columns { get; } = new GridColumnMap<ManagedAsset>()
        .Add("id", x => x.Id)
        .Add("code", x => x.AssetNumber)
        .Add("name", x => x.Name)
        .Add("serial_number", x => x.SerialNumber)
        .Add("asset_status", x => x.Status);

    /// <summary>Selects the assets, by name.</summary>
    /// <param name="filters">The filters.</param>
    /// <returns>The query.</returns>
    public IQueryable<ManagedAsset> Select(PlantAssetFilters filters)
    {
        ArgumentNullException.ThrowIfNull(filters);
        var query = assets.Query();
        if (!filters.IncludeClosed)
        {
            var closed = AssetStatuses.ClosedStatuses;
            query = query.Where(x => !closed.Contains(x.Status));
        }

        var profiled = profiles.Query().Select(x => x.AssetId);
        if (filters.Criticality is { } criticality)
        {
            var matching = profiles.Query().Where(x => x.Criticality == criticality).Select(x => x.AssetId);
            query = Match(query, matching, profiled, string.Equals(criticality, QmcPlantVocabulary.DefaultCriticality, StringComparison.Ordinal));
        }

        if (filters.Status is { } status)
        {
            var matching = profiles.Query().Where(x => x.OperationalStatus == status).Select(x => x.AssetId);
            query = Match(query, matching, profiled, string.Equals(status, QmcPlantVocabulary.DefaultOperationalStatus, StringComparison.Ordinal));
        }

        if (filters.NodeType is { } node)
        {
            var matching = profiles.Query().Where(x => x.NodeType == node).Select(x => x.AssetId);
            query = Match(query, matching, profiled, string.Equals(node, QmcPlantVocabulary.DefaultNodeType, StringComparison.Ordinal));
        }

        if (filters.ParentAssetId is { } parent)
        {
            query = query.Where(x => x.ParentAssetId == parent);
        }

        if (filters.Search is { } search)
        {
            query = Search(query, search.Trim().ToLowerInvariant());
        }

        return query.OrderBy(x => x.Name).ThenBy(x => x.AssetNumber);
    }

    private static IQueryable<ManagedAsset> Match(IQueryable<ManagedAsset> query, IQueryable<Guid> matching, IQueryable<Guid> profiled, bool isDefault) => isDefault
        ? query.Where(x => matching.Contains(x.Id) || !profiled.Contains(x.Id))
        : query.Where(x => matching.Contains(x.Id));

    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0001:StringComparison is missing", Justification = "The expression is translated to SQL by EF Core.")]
    private static IQueryable<ManagedAsset> Search(IQueryable<ManagedAsset> query, string term) =>
        query.Where(x => x.Name.ToLower().Contains(term) || x.AssetNumber.ToLower().Contains(term) || (x.SerialNumber != null && x.SerialNumber.ToLower().Contains(term)));
}
