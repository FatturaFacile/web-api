// <copyright file="CmmsAssetSelection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Cmms.Assets;

/// <summary>Builds the filtered query of the asset list; disposed and retired assets are left out.</summary>
/// <param name="assets">The managed assets.</param>
/// <param name="profiles">The plant profiles.</param>
public sealed class CmmsAssetSelection(IRepository<ManagedAsset> assets, IRepository<QmcPlantAssetProfile> profiles)
{
    /// <summary>Gets the sortable and filterable columns.</summary>
    public static GridColumnMap<ManagedAsset> Columns { get; } = new GridColumnMap<ManagedAsset>()
        .Add("id", x => x.Id)
        .Add("code", x => x.AssetNumber)
        .Add("name", x => x.Name)
        .Add("serial_number", x => x.SerialNumber)
        .Add("barcode", x => x.BarcodeTag);

    /// <summary>Builds the query.</summary>
    /// <param name="filters">The filters.</param>
    /// <returns>The query, ordered by code.</returns>
    public IQueryable<ManagedAsset> Select(CmmsAssetFilters filters)
    {
        ArgumentNullException.ThrowIfNull(filters);
        var closed = AssetStatuses.ClosedStatuses;
        var query = assets.Query().Where(x => !closed.Contains(x.Status));
        var profiled = profiles.Query().Select(x => x.AssetId);
        if (filters.Criticality is { } criticality)
        {
            var matching = profiles.Query().Where(x => x.Criticality == criticality).Select(x => x.AssetId);
            query = Match(query, matching, profiled, string.Equals(criticality, QmcPlantVocabulary.DefaultCriticality, StringComparison.Ordinal));
        }

        if (filters.OperationalStatus is { } status)
        {
            var statuses = CmmsVocabulary.ToPlantStatuses(status);
            var matching = profiles.Query().Where(x => statuses.Contains(x.OperationalStatus)).Select(x => x.AssetId);
            query = Match(query, matching, profiled, string.Equals(status, CmmsVocabulary.Active, StringComparison.Ordinal));
        }

        if (filters.AssetLevel is { } level)
        {
            var node = CmmsVocabulary.ToNodeType(level);
            var matching = profiles.Query().Where(x => x.NodeType == node).Select(x => x.AssetId);
            query = Match(query, matching, profiled, string.Equals(level, CmmsVocabulary.DefaultLevel, StringComparison.Ordinal));
        }

        if (filters.ParentId is { } parent)
        {
            query = query.Where(x => x.ParentAssetId == parent);
        }

        if (filters.Search is { } search)
        {
            query = Search(query, search.Trim().ToLowerInvariant());
        }

        return query.OrderBy(x => x.AssetNumber);
    }

    private static IQueryable<ManagedAsset> Match(IQueryable<ManagedAsset> query, IQueryable<Guid> matching, IQueryable<Guid> profiled, bool isDefault) => isDefault
        ? query.Where(x => matching.Contains(x.Id) || !profiled.Contains(x.Id))
        : query.Where(x => matching.Contains(x.Id));

    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0001:StringComparison is missing", Justification = "The expression is translated to SQL by EF Core.")]
    [SuppressMessage("Major Code Smell", "S1067:Expressions should not be too complex", Justification = "One search term is matched against four columns.")]
    private static IQueryable<ManagedAsset> Search(IQueryable<ManagedAsset> query, string term) =>
        query.Where(x => x.Name.ToLower().Contains(term)
            || x.AssetNumber.ToLower().Contains(term)
            || (x.SerialNumber != null && x.SerialNumber.ToLower().Contains(term))
            || (x.BarcodeTag != null && x.BarcodeTag.ToLower().Contains(term)));
}
