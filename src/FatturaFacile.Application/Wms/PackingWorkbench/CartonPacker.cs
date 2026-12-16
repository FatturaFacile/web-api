// <copyright file="CartonPacker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// Best-fit-decreasing cartonization (Laravel "CartonPacker"). The units of the order are sorted from the biggest to the smallest
/// and each goes into the open carton that it fills tightest (volume and weight permitting, dimensions fitting in some
/// orientation); a new carton is opened with the smallest type that takes everything still to pack, or else the biggest type that
/// takes the unit. A last pass moves every carton down to the smallest type that still holds its content. Pure: no database.
/// An item without dimensions has no volume (only its weight counts) and is reported, so nobody trusts a proposal built on a guess.
/// </summary>
public static class CartonPacker
{
    /// <summary>Spreads the items over the cartons.</summary>
    /// <param name="items">The order lines to pack.</param>
    /// <param name="cartons">The carton types that may be used.</param>
    /// <param name="fillFactorPercent">The share of the inner volume of a carton that goods can really fill.</param>
    /// <returns>The proposed parcels and what fits none.</returns>
    public static CartonPlanDto Pack(IReadOnlyList<CartonPackerItem> items, IReadOnlyList<PackagingType> cartons, decimal fillFactorPercent)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(cartons);
        var types = Types(cartons, fillFactorPercent);
        var units = Units(items)
            .OrderByDescending(u => u.Volume)
            .ThenByDescending(u => u.Weight)
            .ThenBy(u => u.Sku, StringComparer.Ordinal)
            .ToList();
        var missing = items.Where(i => Dimensions(i) is null).Select(i => i.Sku).Distinct(StringComparer.Ordinal).ToList();
        var open = new List<OpenCarton>();
        var unpackable = new List<(PackUnit Unit, string Reason)>();
        var remainingVolume = units.Sum(u => u.Volume);
        var remainingWeight = units.Sum(u => u.Weight);
        foreach (var unit in units)
        {
            var bestIndex = BestOpenCarton(open, types, unit);
            OpenCarton target;
            if (bestIndex is null)
            {
                var typeIndex = NewCartonType(types, unit, remainingVolume, remainingWeight);
                remainingVolume -= unit.Volume;
                remainingWeight -= unit.Weight;
                if (typeIndex is null)
                {
                    unpackable.Add((unit, Reason(types, unit)));
                    continue;
                }

                target = new OpenCarton(typeIndex.Value);
                open.Add(target);
            }
            else
            {
                target = open[bestIndex.Value];
                remainingVolume -= unit.Volume;
                remainingWeight -= unit.Weight;
            }

            target.Volume += unit.Volume;
            target.Weight += unit.Weight;
            target.Members.Add(unit);
        }

        var parcels = open.ConvertAll(carton =>
        {
            carton.Type = RightSize(types, carton);
            return Present(types[carton.Type], carton);
        });
        return new CartonPlanDto(
            parcels,
            MergeUnpackable(unpackable),
            missing,
            new CartonPlanSummaryDto(parcels.Count, Math.Round(parcels.Sum(p => p.GrossWeightKg), 3, MidpointRounding.AwayFromZero), unpackable.Count));
    }

    private static decimal[]? Dimensions(CartonPackerItem item)
    {
        if (item.LengthCm is not { } length || item.WidthCm is not { } width || item.HeightCm is not { } height)
        {
            return null;
        }

        decimal[] dims = [length, width, height];
        Array.Sort(dims);
        return dims;
    }

    private static List<CartonSlot> Types(IReadOnlyList<PackagingType> cartons, decimal fillFactorPercent)
    {
        var types = new List<CartonSlot>(cartons.Count);
        foreach (var carton in cartons)
        {
            decimal[] dims = [carton.LengthCm, carton.WidthCm, carton.HeightCm];
            Array.Sort(dims);
            var inner = dims[0] * dims[1] * dims[2];
            types.Add(new CartonSlot(carton, dims, inner, inner * fillFactorPercent / 100m, carton.MaxWeightKg is { } max ? max - carton.TareKg : null));
        }

        return [.. types.OrderBy(t => t.Usable).ThenBy(t => t.Carton.UnitCost ?? 0m)];
    }

    private static List<PackUnit> Units(IReadOnlyList<CartonPackerItem> items)
    {
        var units = new List<PackUnit>();
        foreach (var item in items)
        {
            var dims = Dimensions(item);
            var unitVolume = dims is null ? 0m : dims[0] * dims[1] * dims[2];
            var whole = (int)decimal.Truncate(item.Quantity);
            var fraction = Math.Round(item.Quantity - whole, 4, MidpointRounding.AwayFromZero);
            var factors = new List<decimal>(Enumerable.Repeat(1m, whole));
            if (fraction > 0m)
            {
                factors.Add(fraction);
            }

            units.AddRange(factors.Select(factor => new PackUnit(item.Key, item.Sku, factor, item.UnitWeightKg * factor, unitVolume * factor, dims)));
        }

        return units;
    }

    private static bool Holds(CartonSlot type, PackUnit unit)
    {
        if (unit.Dims is not null)
        {
            for (var index = 0; index < unit.Dims.Length; index++)
            {
                if (unit.Dims[index] > type.Dims[index])
                {
                    return false;
                }
            }
        }

        return type.Payload is null || unit.Weight <= type.Payload;
    }

    private static int? BestOpenCarton(List<OpenCarton> open, List<CartonSlot> types, PackUnit unit)
    {
        int? best = null;
        decimal? bestLeft = null;
        for (var index = 0; index < open.Count; index++)
        {
            var carton = open[index];
            var type = types[carton.Type];
            var volume = carton.Volume + unit.Volume;
            var weight = carton.Weight + unit.Weight;
            if (!Holds(type, unit) || volume > type.Usable || (type.Payload is not null && weight > type.Payload))
            {
                continue;
            }

            var left = type.Usable - volume;
            if (bestLeft is null || left < bestLeft)
            {
                best = index;
                bestLeft = left;
            }
        }

        return best;
    }

    private static int? NewCartonType(List<CartonSlot> types, PackUnit unit, decimal remainingVolume, decimal remainingWeight)
    {
        var candidates = Enumerable.Range(0, types.Count).Where(index => Holds(types[index], unit) && unit.Volume <= types[index].Usable).ToList();
        if (candidates.Count == 0)
        {
            return null;
        }

        foreach (var index in candidates)
        {
            var type = types[index];
            if (remainingVolume <= type.Usable && (type.Payload is null || remainingWeight <= type.Payload))
            {
                return index;
            }
        }

        return candidates[^1];
    }

    private static int RightSize(List<CartonSlot> types, OpenCarton carton)
    {
        for (var index = 0; index < carton.Type; index++)
        {
            var type = types[index];
            if (carton.Volume > type.Usable || (type.Payload is not null && carton.Weight > type.Payload))
            {
                continue;
            }

            if (carton.Members.TrueForAll(unit => Holds(type, unit)))
            {
                return index;
            }
        }

        return carton.Type;
    }

    private static CartonProposalDto Present(CartonSlot type, OpenCarton carton)
    {
        var items = new List<CartonProposalItemDto>();
        foreach (var unit in carton.Members)
        {
            var at = items.FindIndex(i => i.SalesOrderLineId == unit.Key);
            if (at < 0)
            {
                items.Add(new CartonProposalItemDto(unit.Key, unit.Sku, unit.Factor));
            }
            else
            {
                items[at] = items[at] with { Quantity = Math.Round(items[at].Quantity + unit.Factor, 4, MidpointRounding.AwayFromZero) };
            }
        }

        var definition = type.Carton;
        var content = Math.Round(carton.Weight, 3, MidpointRounding.AwayFromZero);
        return new CartonProposalDto(
            definition.Code,
            definition.Name,
            definition.LengthCm,
            definition.WidthCm,
            definition.HeightCm,
            Math.Round(definition.TareKg, 3, MidpointRounding.AwayFromZero),
            content,
            Math.Round(content + definition.TareKg, 3, MidpointRounding.AwayFromZero),
            Math.Round(carton.Volume, 2, MidpointRounding.AwayFromZero),
            type.Inner > 0m ? Math.Round(carton.Volume * 100m / type.Inner, 2, MidpointRounding.AwayFromZero) : 0m,
            items);
    }

    private static string Reason(List<CartonSlot> types, PackUnit unit)
    {
        var reason = "volume";
        if (!types.Exists(type => Holds(type, unit)))
        {
            reason = types.Exists(type => DimensionsFit(type, unit)) ? "weight" : "dimensions";
        }

        return reason;
    }

    private static bool DimensionsFit(CartonSlot type, PackUnit unit)
    {
        for (var index = 0; index < (unit.Dims?.Length ?? 0); index++)
        {
            if (unit.Dims![index] > type.Dims[index])
            {
                return false;
            }
        }

        return true;
    }

    private static List<UnpackableItemDto> MergeUnpackable(List<(PackUnit Unit, string Reason)> unpackable)
    {
        var merged = new List<UnpackableItemDto>();
        foreach (var (unit, reason) in unpackable)
        {
            var at = merged.FindIndex(m => m.SalesOrderLineId == unit.Key);
            if (at < 0)
            {
                merged.Add(new UnpackableItemDto(unit.Key, unit.Sku, unit.Factor, reason));
            }
            else
            {
                merged[at] = merged[at] with { Quantity = Math.Round(merged[at].Quantity + unit.Factor, 4, MidpointRounding.AwayFromZero) };
            }
        }

        return merged;
    }

    private sealed record CartonSlot(PackagingType Carton, decimal[] Dims, decimal Inner, decimal Usable, decimal? Payload);

    private sealed record PackUnit(Guid Key, string Sku, decimal Factor, decimal Weight, decimal Volume, decimal[]? Dims);

    private sealed class OpenCarton(int type)
    {
        public int Type { get; set; } = type;

        public decimal Volume { get; set; }

        public decimal Weight { get; set; }

        public List<PackUnit> Members { get; } = [];
    }
}
