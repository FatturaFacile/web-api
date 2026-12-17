// <copyright file="PlantAssetBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.QualityMaintenance.Assets;

/// <summary>Loads fixed assets with their plant profile.</summary>
/// <param name="assets">The assets.</param>
/// <param name="profiles">The profiles.</param>
/// <param name="orders">The work orders.</param>
public sealed class PlantAssetBook(IRepository<ManagedAsset> assets, IRepository<QmcPlantAssetProfile> profiles, IRepository<MaintenanceWorkOrder> orders)
{
    /// <summary>Loads an asset.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The asset.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">When it does not exist.</exception>
    public async Task<ManagedAsset> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await assets.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.AssetNotFound();

    /// <summary>Loads the profile of an asset, or prepares a new one.</summary>
    /// <param name="assetId">The asset.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The profile and whether it is new.</returns>
    public async Task<(QmcPlantAssetProfile Profile, bool IsNew)> ProfileAsync(Guid assetId, CancellationToken cancellationToken)
    {
        var rows = await profiles.ListAsync(x => x.AssetId == assetId, cancellationToken).ConfigureAwait(false);
        return rows.Count > 0 ? (rows[0], false) : (new QmcPlantAssetProfile { AssetId = assetId }, true);
    }

    /// <summary>Adds or updates a profile; the caller saves.</summary>
    /// <param name="profile">The profile.</param>
    /// <param name="isNew">Whether it is new.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    public async Task StoreAsync(QmcPlantAssetProfile profile, bool isNew, CancellationToken cancellationToken)
    {
        if (isNew)
        {
            await profiles.AddAsync(profile, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            profiles.Update(profile);
        }
    }

    /// <summary>Describes one asset.</summary>
    /// <param name="asset">The asset.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The description.</returns>
    public async Task<PlantAssetDto> DescribeAsync(ManagedAsset asset, CancellationToken cancellationToken) =>
        (await DescribeAsync([asset], cancellationToken).ConfigureAwait(false))[0];

    /// <summary>Describes assets.</summary>
    /// <param name="rows">The assets.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The descriptions, in the order given.</returns>
    public Task<IReadOnlyList<PlantAssetDto>> DescribeAsync(IReadOnlyList<ManagedAsset> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return DescribeCoreAsync(rows, cancellationToken);
    }

    private static JsonElement? Parse(string? json) => json is null ? null : JsonSerializer.Deserialize<JsonElement>(json);

    private static PlantAssetDto Describe(ManagedAsset asset, QmcPlantAssetProfile? profile, int open) => new()
    {
        AssetId = asset.Id,
        Code = asset.AssetNumber,
        Name = asset.Name,
        SerialNumber = asset.SerialNumber,
        ParentAssetId = asset.ParentAssetId,
        AssetStatus = asset.Status,
        HasProfile = profile is not null,
        Criticality = profile?.Criticality ?? QmcPlantVocabulary.DefaultCriticality,
        OperationalStatus = profile?.OperationalStatus ?? QmcPlantVocabulary.DefaultOperationalStatus,
        NodeType = profile?.NodeType ?? QmcPlantVocabulary.DefaultNodeType,
        Manufacturer = profile?.Manufacturer,
        Model = profile?.Model,
        OperatingHours = AssetFormat.Money(profile?.OperatingHours ?? 0m),
        CycleCount = profile?.CycleCount ?? 0,
        HoursMeterCode = profile?.HoursMeterCode ?? "hours",
        CyclesMeterCode = QmcPlantVocabulary.CyclesMeterCode,
        SpareParts = Parse(profile?.SpareParts),
        TechnicalSpecs = Parse(profile?.TechnicalSpecs),
        OpenWorkOrders = open,
    };

    private async Task<IReadOnlyList<PlantAssetDto>> DescribeCoreAsync(IReadOnlyList<ManagedAsset> rows, CancellationToken cancellationToken)
    {
        var ids = rows.Select(x => x.Id).ToList();
        var profileByAsset = (await profiles.ListAsync(x => ids.Contains(x.AssetId), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.AssetId);
        var statuses = MaintenanceStatuses.Open;
        var open = (await orders.ListAsync(x => ids.Contains(x.AssetId) && statuses.Contains(x.Status), cancellationToken).ConfigureAwait(false))
            .GroupBy(x => x.AssetId)
            .ToDictionary(x => x.Key, x => x.Count());
        return [.. rows.Select(x => Describe(x, profileByAsset.GetValueOrDefault(x.Id), open.GetValueOrDefault(x.Id)))];
    }
}
