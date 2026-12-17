// <copyright file="MpsRccp.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterSchedule.Engine;

/// <summary>Rough-cut capacity planning.</summary>
public static class MpsRccp
{
    /// <summary>The load reported when there is demand and no capacity.</summary>
    public const decimal MaxLoadPct = 9999.99m;

    /// <summary>Loads the work centres with the receipts.</summary>
    /// <param name="receipts">The receipts: bucket, item and quantity.</param>
    /// <param name="routings">The routing loads per item.</param>
    /// <param name="available">The available hours per work centre, one per bucket.</param>
    /// <returns>The load of every work centre and bucket.</returns>
    public static IReadOnlyList<MpsLoad> Calculate(
        IEnumerable<(int Bucket, Guid Item, decimal Quantity)> receipts,
        IReadOnlyDictionary<Guid, IReadOnlyList<MpsRoutingLoad>> routings,
        IReadOnlyDictionary<Guid, IReadOnlyList<decimal>> available)
    {
        ArgumentNullException.ThrowIfNull(receipts);
        ArgumentNullException.ThrowIfNull(routings);
        ArgumentNullException.ThrowIfNull(available);
        var required = new Dictionary<(Guid Center, int Bucket), decimal>();
        foreach (var (bucket, item, quantity) in receipts.Where(r => r.Quantity > 0m))
        {
            foreach (var load in routings.GetValueOrDefault(item) ?? [])
            {
                var key = (load.WorkCenterId, bucket);
                required[key] = required.GetValueOrDefault(key) + (quantity * load.RunHoursPerUnit) + load.SetupHours;
            }
        }

        var loads = available.OrderBy(c => c.Key).SelectMany(c => c.Value.Select((hours, bucket) =>
        {
            var need = Math.Round(required.GetValueOrDefault((c.Key, bucket)), 4, MidpointRounding.AwayFromZero);
            var percentage = need > 0m ? MaxLoadPct : 0m;
            if (hours > 0m)
            {
                percentage = Math.Min(MaxLoadPct, Math.Round(need / hours * 100m, 2, MidpointRounding.AwayFromZero));
            }

            return new MpsLoad(c.Key, bucket, hours, need, percentage, percentage > 100m);
        }));
        return [.. loads];
    }
}
