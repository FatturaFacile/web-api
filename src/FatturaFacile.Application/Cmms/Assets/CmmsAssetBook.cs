// <copyright file="CmmsAssetBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Cmms.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Cmms.Assets;

/// <summary>Reads the assets with their plant profile, CMMS details and latest meter reading.</summary>
/// <param name="assets">The managed assets.</param>
/// <param name="profiles">The plant profiles.</param>
/// <param name="details">The CMMS details.</param>
/// <param name="readings">The meter readings.</param>
/// <param name="executor">The query executor.</param>
public sealed class CmmsAssetBook(
    IRepository<ManagedAsset> assets,
    IRepository<QmcPlantAssetProfile> profiles,
    IRepository<CmmsAssetDetail> details,
    IRepository<AssetMeterReading> readings,
    IQueryExecutor executor)
{
    private const char Separator = '/';

    private static readonly JsonElement NoSpecs = JsonSerializer.SerializeToElement(new Dictionary<string, object>(StringComparer.Ordinal));

    /// <summary>Gets an asset.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The asset.</returns>
    /// <exception cref="EntityNotFoundException">The asset does not exist.</exception>
    public async Task<ManagedAsset> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await assets.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw CmmsErrors.AssetNotFound();

    /// <summary>Gets the plant profile of an asset, new when it has none.</summary>
    /// <param name="assetId">The asset.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The profile.</returns>
    public async Task<(QmcPlantAssetProfile Profile, bool IsNew)> ProfileAsync(Guid assetId, CancellationToken cancellationToken)
    {
        var rows = await profiles.ListAsync(x => x.AssetId == assetId, cancellationToken).ConfigureAwait(false);
        return rows.Count > 0 ? (rows[0], false) : (new QmcPlantAssetProfile { AssetId = assetId }, true);
    }

    /// <summary>Gets the CMMS details of an asset, new when it has none.</summary>
    /// <param name="assetId">The asset.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The details.</returns>
    public async Task<(CmmsAssetDetail Detail, bool IsNew)> DetailAsync(Guid assetId, CancellationToken cancellationToken)
    {
        var rows = await details.ListAsync(x => x.AssetId == assetId, cancellationToken).ConfigureAwait(false);
        return rows.Count > 0 ? (rows[0], false) : (new CmmsAssetDetail { AssetId = assetId }, true);
    }

    /// <summary>Reads the parent links of every asset.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The hierarchy.</returns>
    public async Task<CmmsHierarchy> HierarchyAsync(CancellationToken cancellationToken)
    {
        var rows = await executor.ToListAsync(assets.Query().Select(x => new { x.Id, x.ParentAssetId }), cancellationToken).ConfigureAwait(false);
        return new CmmsHierarchy(rows.ToDictionary(x => x.Id, x => x.ParentAssetId));
    }

    /// <summary>Gets the latest reading of a meter.</summary>
    /// <param name="assetId">The asset.</param>
    /// <param name="meterCode">The meter code.</param>
    /// <param name="until">The latest time to consider.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The reading, or <see langword="null"/>.</returns>
    public async Task<AssetMeterReading?> LatestReadingAsync(Guid assetId, string meterCode, DateTime until, CancellationToken cancellationToken)
    {
        var query = readings.Query()
            .Where(x => x.AssetId == assetId && x.MeterCode == meterCode && x.ReadAt <= until)
            .OrderByDescending(x => x.ReadAt)
            .ThenByDescending(x => x.ReadingValue)
            .Take(1);
        var rows = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return rows.Count > 0 ? rows[0] : null;
    }

    /// <summary>Describes one asset.</summary>
    /// <param name="asset">The asset.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The description.</returns>
    public async Task<CmmsAssetDto> DescribeAsync(ManagedAsset asset, CancellationToken cancellationToken) =>
        (await DescribeAsync([asset], cancellationToken).ConfigureAwait(false))[0];

    /// <summary>Describes assets.</summary>
    /// <param name="rows">The assets.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The descriptions, in the same order.</returns>
    public Task<IReadOnlyList<CmmsAssetDto>> DescribeAsync(IReadOnlyList<ManagedAsset> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return DescribeCoreAsync(rows, cancellationToken);
    }

    private static CmmsAssetDto Describe(ManagedAsset asset, QmcPlantAssetProfile? profile, CmmsAssetDetail? detail, AssetMeterReading? latest, CmmsHierarchy hierarchy)
    {
        var chain = hierarchy.Chain(asset.Id);
        return new CmmsAssetDto
        {
            Id = asset.Id,
            ParentId = asset.ParentAssetId,
            Path = $"{Separator}{string.Join(Separator, chain)}{Separator}",
            Depth = chain.Count,
            AssetLevel = CmmsVocabulary.ToLevel(profile?.NodeType),
            Code = asset.AssetNumber,
            Name = asset.Name,
            Description = asset.Description,
            SerialNumber = asset.SerialNumber,
            Manufacturer = profile?.Manufacturer,
            Model = profile?.Model,
            ManufactureYear = detail?.ManufactureYear,
            InstallationDate = detail?.InstallationDate,
            WarrantyExpiresAt = asset.WarrantyExpiryDate,
            Criticality = profile?.Criticality ?? QmcPlantVocabulary.DefaultCriticality,
            OperationalStatus = CmmsVocabulary.ToStatus(profile?.OperationalStatus),
            Location = detail?.Location,
            Department = detail?.Department,
            Specs = profile?.TechnicalSpecs is { } specs ? JsonSerializer.Deserialize<JsonElement>(specs) : NoSpecs,
            Barcode = asset.BarcodeTag,
            MeterType = detail?.MeterType,
            MeterUnit = detail?.MeterUnit,
            CurrentReading = latest?.ReadingValue ?? 0m,
            LastReadingAt = latest?.ReadAt,
            OperatingHoursPerDay = detail?.OperatingHoursPerDay ?? CmmsVocabulary.DefaultOperatingHoursPerDay,
            ChildrenCount = hierarchy.Children(asset.Id),
            CreatedAt = asset.CreatedAt,
            UpdatedAt = asset.UpdatedAt,
        };
    }

    private async Task<IReadOnlyList<CmmsAssetDto>> DescribeCoreAsync(IReadOnlyList<ManagedAsset> rows, CancellationToken cancellationToken)
    {
        var ids = rows.Select(x => x.Id).ToList();
        var profileByAsset = (await profiles.ListAsync(x => ids.Contains(x.AssetId), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.AssetId);
        var detailByAsset = (await details.ListAsync(x => ids.Contains(x.AssetId), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.AssetId);
        var hierarchy = await HierarchyAsync(cancellationToken).ConfigureAwait(false);
        var described = new List<CmmsAssetDto>(rows.Count);
        foreach (var asset in rows)
        {
            var profile = profileByAsset.GetValueOrDefault(asset.Id);
            var detail = detailByAsset.GetValueOrDefault(asset.Id);
            AssetMeterReading? latest = null;
            if (detail?.MeterType is { } meter)
            {
                var code = CmmsVocabulary.MeterCode(meter, profile?.HoursMeterCode ?? "hours");
                latest = await LatestReadingAsync(asset.Id, code, DateTime.MaxValue, cancellationToken).ConfigureAwait(false);
            }

            described.Add(Describe(asset, profile, detail, latest, hierarchy));
        }

        return described;
    }
}
