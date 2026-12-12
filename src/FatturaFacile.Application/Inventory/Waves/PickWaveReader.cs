// <copyright file="PickWaveReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Inventory.Picking;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Waves;

/// <summary>
/// Builds the <see cref="PickWaveDto"/> of waves.
/// </summary>
/// <param name="lists">The pick lists.</param>
/// <param name="dtos">The pick list DTO builder.</param>
public sealed class PickWaveReader(IRepository<StockPickList> lists, StockPickListDtoBuilder dtos)
{
    /// <summary>
    /// Presents waves.
    /// </summary>
    /// <param name="waves">The waves.</param>
    /// <param name="withLists">Whether to show the pick lists in full instead of as references.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTOs, in the order of the waves.</returns>
    public Task<IReadOnlyList<PickWaveDto>> PresentAsync(IReadOnlyList<PickWave> waves, bool withLists, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(waves);
        return PresentCoreAsync(waves, withLists, cancellationToken);
    }

    private static JsonElement ShortagesOf(PickWave wave) =>
        wave.Shortages is { Length: > 0 } json ? JsonSerializer.Deserialize<JsonElement>(json) : JsonSerializer.Deserialize<JsonElement>("[]");

    private async Task<IReadOnlyList<PickWaveDto>> PresentCoreAsync(IReadOnlyList<PickWave> waves, bool withLists, CancellationToken cancellationToken)
    {
        var ids = waves.Select(w => w.Id).ToArray();
        var rows = ids.Length == 0 ? [] : await lists.ListAsync(l => l.PickWaveId != null && ids.Contains(l.PickWaveId.Value), cancellationToken).ConfigureAwait(false);
        var ordered = rows.OrderBy(l => l.PickListNumber, StringComparer.Ordinal).ToList();
        var full = withLists ? (await dtos.BuildAsync(ordered, cancellationToken).ConfigureAwait(false)).ToDictionary(d => d.Id) : [];
        return
        [
            .. waves.Select(w => new PickWaveDto(
                w.Id,
                w.WaveNumber,
                w.WarehouseId,
                w.Status,
                w.StagingBinId,
                w.AssignedPickerUserId,
                ShortagesOf(w),
                w.ReleasedAt,
                w.CompletedAt,
                [.. ordered.Where(l => l.PickWaveId == w.Id).Select(l => withLists ? (object)full[l.Id] : new PickWaveListRefDto(l.Id, l.PickListNumber, l.Status))])),
        ];
    }
}
