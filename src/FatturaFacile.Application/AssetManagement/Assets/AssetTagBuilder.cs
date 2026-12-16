// <copyright file="AssetTagBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Encodings.Web;
using System.Text.Json;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AssetManagement.Assets;

/// <summary>Builds the tag data of assets (Laravel "AssetTagService").</summary>
/// <param name="locations">The locations.</param>
public sealed class AssetTagBuilder(IRepository<AssetLocation> locations)
{
    private static readonly JsonSerializerOptions PayloadOptions = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    /// <summary>Builds the tags of assets.</summary>
    /// <param name="assets">The assets.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tags, in the order of the assets.</returns>
    public Task<IReadOnlyList<AssetTagDto>> BuildAsync(IReadOnlyList<ManagedAsset> assets, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(assets);
        return BuildCoreAsync(assets, cancellationToken);
    }

    private static AssetTagDto Build(ManagedAsset asset, string? locationName)
    {
        var payload = JsonSerializer.Serialize(
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["type"] = "eam_asset",
                ["tenant"] = asset.TenantId?.ToString() ?? string.Empty,
                ["id"] = asset.Id.ToString(),
                ["number"] = asset.AssetNumber,
            },
            PayloadOptions);
        string?[] lines = [asset.Name, asset.AssetNumber, asset.SerialNumber is null ? null : "S/N " + asset.SerialNumber, locationName];
        return new AssetTagDto
        {
            AssetId = asset.Id,
            AssetNumber = asset.AssetNumber,
            BarcodeValue = string.IsNullOrEmpty(asset.BarcodeTag) ? asset.AssetNumber : asset.BarcodeTag,
            BarcodeSymbology = "code128",
            QrPayload = payload,
            LabelLines = [.. lines.Where(line => !string.IsNullOrEmpty(line)).Select(line => line!)],
        };
    }

    private async Task<IReadOnlyList<AssetTagDto>> BuildCoreAsync(IReadOnlyList<ManagedAsset> assets, CancellationToken cancellationToken)
    {
        var locationIds = assets.Where(a => a.LocationId is not null).Select(a => a.LocationId!.Value).Distinct().ToList();
        var names = locationIds.Count == 0
            ? []
            : (await locations.ListAsync(l => locationIds.Contains(l.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.Id, l => l.Name);
        return [.. assets.Select(a => Build(a, a.LocationId is { } id && names.TryGetValue(id, out var name) ? name : null))];
    }
}
