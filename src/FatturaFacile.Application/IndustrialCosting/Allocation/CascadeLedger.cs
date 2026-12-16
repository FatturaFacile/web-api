// <copyright file="CascadeLedger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Allocation;

/// <summary>Collects the transfers of a secondary allocation.</summary>
/// <param name="centers">The centers.</param>
internal sealed class CascadeLedger(IReadOnlyList<CascadeCenter> centers)
{
    private readonly List<CascadeTransfer> _transfers = [];
    private readonly Dictionary<Guid, decimal> _received = centers.ToDictionary(c => c.Id, _ => 0m);
    private readonly Dictionary<Guid, decimal> _ceded = centers.ToDictionary(c => c.Id, _ => 0m);
    private readonly Dictionary<Guid, decimal> _gross = [];
    private decimal _unallocated;

    /// <summary>Gets what a center has received so far.</summary>
    /// <param name="id">The center.</param>
    /// <returns>The amount.</returns>
    public decimal ReceivedBy(Guid id) => _received[id];

    /// <summary>Spreads the costs of a service center by weight; the last receiver takes the rounding remainder.</summary>
    /// <param name="source">The center.</param>
    /// <param name="pool">The amount.</param>
    /// <param name="targets">The receivers.</param>
    /// <param name="step">The step.</param>
    public void Pass(Guid source, decimal pool, IReadOnlyList<(Guid Id, decimal Weight)> targets, int step)
    {
        _gross[source] = pool;
        if (targets.Count == 0)
        {
            _unallocated += pool;
            return;
        }

        if (pool == 0m)
        {
            return;
        }

        var total = targets.Sum(t => t.Weight);
        var left = pool;
        for (var index = 0; index < targets.Count; index++)
        {
            var share = targets[index].Weight / total;
            var part = index == targets.Count - 1 ? left : Math.Round(pool * share, 4, MidpointRounding.AwayFromZero);
            left -= part;
            _transfers.Add(new CascadeTransfer(source, targets[index].Id, part, Math.Round(share, 6, MidpointRounding.AwayFromZero), step));
            _received[targets[index].Id] += part;
        }

        _ceded[source] = pool;
    }

    /// <summary>Closes the allocation.</summary>
    /// <returns>The outcome.</returns>
    public CascadeResult Result()
    {
        var net = new Dictionary<Guid, decimal>();
        foreach (var center in centers)
        {
            _ = _gross.TryAdd(center.Id, center.Primary + _received[center.Id]);
            net[center.Id] = center.Primary + _received[center.Id] - _ceded[center.Id];
        }

        return new CascadeResult(_transfers, _received, _ceded, _gross, net, _unallocated);
    }
}
