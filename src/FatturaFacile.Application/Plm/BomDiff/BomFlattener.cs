// <copyright file="BomFlattener.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Plm.BomDiff;

/// <summary>Flattens a bill of materials, or an engineering part list, to one line per level and item.</summary>
/// <param name="items">The items.</param>
/// <param name="boms">The bills.</param>
/// <param name="components">The bill lines.</param>
public sealed class BomFlattener(
    IRepository<ManufacturingItem> items,
    IRepository<BillOfMaterials> boms,
    IRepository<BillOfMaterialsComponent> components)
{
    private const int MaxDepth = 25;

    private const int MaxRows = 20000;

    /// <summary>Flattens a bill, sub levels using the latest released revision. Quantities of the same item on the same
    /// level are added up.</summary>
    /// <param name="bom">The bill.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public Task<IReadOnlyList<BomDiffLineDto>> FlattenAsync(BillOfMaterials bom, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(bom);
        return FlattenCoreAsync(bom, cancellationToken);
    }

    /// <summary>Flattens the "parts" of an engineering structure. An item of the company gives its name, unit and cost;
    /// the cost of the part is used when the item has none.</summary>
    /// <param name="structure">The structure, when there is one.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public async Task<IReadOnlyList<BomDiffLineDto>> FlattenPartsAsync(JsonElement? structure, CancellationToken cancellationToken)
    {
        if (structure is not { ValueKind: JsonValueKind.Object } root
            || !root.TryGetProperty("parts", out var parts)
            || parts.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        JsonElement[] all = [.. parts.EnumerateArray()];
        var rows = all.Where(p => p.ValueKind == JsonValueKind.Object && Text(p, "item_code") is not null).Take(MaxRows).ToList();
        var codes = rows.Select(p => Text(p, "item_code")!).Distinct(StringComparer.Ordinal).ToList();
        var byCode = (await items.ListAsync(i => codes.Contains(i.ItemCode), cancellationToken).ConfigureAwait(false))
            .GroupBy(i => i.ItemCode, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.Ordinal);
        var result = new Dictionary<string, BomDiffLineDto>(StringComparer.Ordinal);
        foreach (var part in rows)
        {
            var code = Text(part, "item_code")!;
            var item = byCode.GetValueOrDefault(code);
            var cost = item?.StandardUnitCost ?? 0m;
            if (cost <= 0m)
            {
                cost = Number(part, "unit_cost") ?? 0m;
            }

            var level = (int)Math.Clamp(Number(part, "level") ?? 1m, 1m, MaxDepth);
            var parent = Text(part, "parent_code");
            Add(result, new BomDiffLineDto
            {
                Level = level,
                ComponentItemId = item?.Id,
                ItemCode = code,
                ItemName = item?.Name ?? Text(part, "name") ?? code,
                Uom = item?.Uom ?? Text(part, "uom") ?? "PCS",
                Quantity = Number(part, "quantity") ?? 1m,
                UnitCost = cost,
                Path = parent is null ? [code] : [parent, code],
            });
        }

        return [.. result.Values];
    }

    private static string? Text(JsonElement part, string name) =>
        part.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(value.GetString())
            ? value.GetString()
            : null;

    /// <summary>Reads a number; amounts beyond the limit of the stock ledger are ignored so that the rollup cannot overflow.</summary>
    /// <param name="part">The part.</param>
    /// <param name="name">The property.</param>
    /// <returns>The number, or null.</returns>
    private static decimal? Number(JsonElement part, string name)
    {
        if (!part.TryGetProperty(name, out var value))
        {
            return null;
        }

        var number = 0m;
        var read = (value.ValueKind == JsonValueKind.Number && value.TryGetDecimal(out number))
            || (value.ValueKind == JsonValueKind.String && decimal.TryParse(value.GetString(), NumberStyles.Number, CultureInfo.InvariantCulture, out number));
        return read && Math.Abs(number) <= MasterDataRules.MaxAmount ? number : null;
    }

    private static void Add(Dictionary<string, BomDiffLineDto> result, BomDiffLineDto line)
    {
        var key = string.Create(CultureInfo.InvariantCulture, $"{line.Level}:{line.ItemCode}");
        var known = result.GetValueOrDefault(key);
        var total = MasterDataRules.Round(line.Quantity) + (known?.Quantity ?? 0m);
        result[key] = line with
        {
            Key = key,
            Quantity = total,
            UnitCost = MasterDataRules.Round(line.UnitCost),
            ExtendedCost = MasterDataRules.Round(total * line.UnitCost),
            Path = known?.Path ?? line.Path,
        };
    }

    private async Task<IReadOnlyList<BomDiffLineDto>> FlattenCoreAsync(BillOfMaterials bom, CancellationToken cancellationToken)
    {
        var result = new Dictionary<string, BomDiffLineDto>(StringComparer.Ordinal);
        var queue = new Queue<(BillOfMaterials Bom, decimal Multiplier, List<Guid> Seen, List<string> Trail)>();
        queue.Enqueue((bom, 1m, [bom.ItemId], []));
        var visitedRows = 0;
        while (queue.TryDequeue(out var step))
        {
            var bomId = step.Bom.Id;
            var ratio = step.Multiplier / (step.Bom.BaseQuantity > 0m ? step.Bom.BaseQuantity : 1m);
            var lines = await components.ListAsync(c => c.BomId == bomId, cancellationToken).ConfigureAwait(false);
            foreach (var line in lines.OrderBy(l => l.Sequence).ThenBy(l => l.Id))
            {
                if (await items.GetByIdAsync(line.ComponentItemId, cancellationToken).ConfigureAwait(false) is not { } item)
                {
                    continue;
                }

                if (step.Seen.Contains(item.Id))
                {
                    throw MasterDataErrors.BomCircular([.. step.Trail, item.ItemCode]);
                }

                if (step.Seen.Count > MaxDepth || ++visitedRows > MaxRows)
                {
                    throw MasterDataErrors.BomTooDeep(MaxDepth);
                }

                var quantity = line.QuantityPer * ratio;
                List<string> trail = [.. step.Trail, item.ItemCode];
                Add(result, new BomDiffLineDto
                {
                    Level = step.Seen.Count,
                    ComponentItemId = item.Id,
                    ItemCode = item.ItemCode,
                    ItemName = item.Name,
                    Uom = line.Uom,
                    Quantity = quantity,
                    UnitCost = item.StandardUnitCost,
                    Path = trail,
                });
                var itemId = item.Id;
                var sub = (await boms.ListAsync(
                        b => b.ItemId == itemId && b.Status != ManufacturingVocabulary.Draft && b.Status != ManufacturingVocabulary.PendingEcoApproval,
                        cancellationToken).ConfigureAwait(false))
                    .OrderByDescending(b => b.Version).FirstOrDefault();
                if (sub is not null)
                {
                    queue.Enqueue((sub, quantity, [.. step.Seen, item.Id], trail));
                }
            }
        }

        return [.. result.Values];
    }
}
