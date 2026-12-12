// <copyright file="PalletPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Pallets;

/// <summary>
/// First fit decreasing layer planner: stackable parcels first, heaviest and largest at the bottom.
/// </summary>
public static class PalletPlanner
{
    /// <summary>Plans the pallets of the parcels of one destination.</summary>
    /// <param name="parcels">The parcels.</param>
    /// <param name="spec">The pallet limits.</param>
    /// <returns>The pallets and the parcels left out.</returns>
    public static PalletPlanResult Plan(IReadOnlyList<PalletCandidate> parcels, PalletSpec spec)
    {
        ArgumentNullException.ThrowIfNull(parcels);
        ArgumentNullException.ThrowIfNull(spec);
        var layerArea = spec.LengthCm * spec.WidthCm * spec.LayerFillPercent / 100m;
        var unplaced = new List<UnplacedParcelDto>();
        var placeable = new List<PalletCandidate>();
        foreach (var parcel in parcels)
        {
            if (Rejection(parcel, spec, layerArea) is { } reason)
            {
                unplaced.Add(new UnplacedParcelDto(parcel.Id, parcel.OrderId, reason));
            }
            else
            {
                placeable.Add(parcel);
            }
        }

        var pallets = new List<PalletDraft>();
        foreach (var parcel in placeable.OrderBy(p => !p.IsStackable).ThenByDescending(p => p.WeightKg).ThenByDescending(Area).ThenBy(p => p.Id))
        {
            if (!pallets.Exists(p => TryPlace(p, parcel, spec, layerArea)))
            {
                var pallet = new PalletDraft();
                _ = TryPlace(pallet, parcel, spec, layerArea);
                pallets.Add(pallet);
            }
        }

        return new PalletPlanResult(pallets.ConvertAll(p => Present(p, spec)), unplaced);
    }

    private static decimal Area(PalletCandidate parcel) => parcel.LengthCm!.Value * parcel.WidthCm!.Value;

    private static string? Rejection(PalletCandidate parcel, PalletSpec spec, decimal layerArea)
    {
        if (parcel is not { LengthCm: { } length, WidthCm: { } width, HeightCm: { } height })
        {
            return "dimensions";
        }

        if (Math.Min(length, width) > Math.Min(spec.LengthCm, spec.WidthCm)
            || Math.Max(length, width) > Math.Max(spec.LengthCm, spec.WidthCm)
            || length * width > layerArea)
        {
            return "footprint";
        }

        var overweight = parcel.WeightKg + spec.TareKg > spec.MaxWeightKg ? "weight" : null;
        return height > spec.MaxHeightCm ? "height" : overweight;
    }

    private static bool TryPlace(PalletDraft pallet, PalletCandidate parcel, PalletSpec spec, decimal layerArea)
    {
        if (pallet.WeightKg + parcel.WeightKg + spec.TareKg > spec.MaxWeightKg)
        {
            return false;
        }

        var height = parcel.HeightCm!.Value;
        if (pallet.Layers.Count > 0)
        {
            var top = pallet.Layers[^1];
            var topHeight = Math.Max(height, top.HeightCm);
            if (top.AreaCm2 + Area(parcel) <= layerArea && pallet.HeightCm - top.HeightCm + topHeight <= spec.MaxHeightCm)
            {
                top.AreaCm2 += Area(parcel);
                top.HeightCm = topHeight;
                Settle(pallet, top, parcel);
                return true;
            }

            if (pallet.IsCapped)
            {
                return false;
            }
        }

        if (pallet.HeightCm + height > spec.MaxHeightCm)
        {
            return false;
        }

        var layer = new PalletLayer { AreaCm2 = Area(parcel), HeightCm = height };
        pallet.Layers.Add(layer);
        Settle(pallet, layer, parcel);
        return true;
    }

    private static void Settle(PalletDraft pallet, PalletLayer layer, PalletCandidate parcel)
    {
        layer.Parcels.Add(parcel);
        pallet.WeightKg += parcel.WeightKg;
        pallet.IsCapped = pallet.IsCapped || !parcel.IsStackable;
    }

    private static PlannedPalletDto Present(PalletDraft pallet, PalletSpec spec)
    {
        var placements = pallet.Layers.SelectMany((layer, layerIndex) => layer.Parcels.Select((p, position) => new PalletParcelPlacement(
            p.Id,
            p.OrderId,
            layerIndex + 1,
            position + 1,
            p.WeightKg,
            Math.Round(Area(p) * p.HeightCm!.Value / 1_000_000m, 5, MidpointRounding.ToZero),
            p.IsStackable))).ToList();
        var volume = pallet.Layers.SelectMany(l => l.Parcels).Sum(p => Area(p) * p.HeightCm!.Value);
        var envelope = spec.LengthCm * spec.WidthCm * pallet.HeightCm;
        return new PlannedPalletDto(
            placements,
            placements.Count,
            placements.Select(p => p.SalesOrderId).Distinct().Count(),
            pallet.Layers.Count,
            pallet.WeightKg,
            pallet.WeightKg + spec.TareKg,
            Math.Round(volume / 1_000_000m, 5, MidpointRounding.ToZero),
            pallet.HeightCm,
            envelope > 0m ? Math.Round(volume * 100m / envelope, 2, MidpointRounding.ToZero) : 0m,
            pallet.IsCapped);
    }
}
