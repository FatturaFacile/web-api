// <copyright file="CascadeAllocator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.IndustrialCosting;

namespace FatturaFacile.Application.IndustrialCosting.Allocation;

/// <summary>
/// The arithmetic of the BAB secondary allocation (Laravel "CascadeAllocator"). Step-down: the service centers cede their primary
/// plus received costs to the centers that come after them. Reciprocal: the mutual services are solved as X = P + Aᵀ·X and the
/// totals are spread to every receiver.
/// </summary>
public static class CascadeAllocator
{
    /// <summary>Runs the waterfall.</summary>
    /// <param name="centers">The centers.</param>
    /// <param name="weights">The weight of every supplier and receiver pair.</param>
    /// <returns>The outcome.</returns>
    public static CascadeResult StepDown(IReadOnlyList<CascadeCenter> centers, IReadOnlyDictionary<(Guid Source, Guid Target), decimal> weights)
    {
        ArgumentNullException.ThrowIfNull(centers);
        ArgumentNullException.ThrowIfNull(weights);
        var ledger = new CascadeLedger(centers);
        var processed = new HashSet<Guid>();
        var step = 0;
        foreach (var service in Services(centers))
        {
            step++;
            var pool = Round(service.Primary + ledger.ReceivedBy(service.Id));
            _ = processed.Add(service.Id);
            var targets = Targets(service.Id, centers, weights, processed);
            ledger.Pass(service.Id, pool, targets, step);
        }

        return ledger.Result();
    }

    /// <summary>Solves the mutual services.</summary>
    /// <param name="centers">The centers.</param>
    /// <param name="weights">The weight of every supplier and receiver pair.</param>
    /// <returns>The outcome.</returns>
    public static CascadeResult Reciprocal(IReadOnlyList<CascadeCenter> centers, IReadOnlyDictionary<(Guid Source, Guid Target), decimal> weights)
    {
        ArgumentNullException.ThrowIfNull(centers);
        ArgumentNullException.ThrowIfNull(weights);
        var services = Services(centers);
        var targets = services.ConvertAll(s => Targets(s.Id, centers, weights, excluded: null));
        var totals = Totals(services, targets);
        var ledger = new CascadeLedger(centers);
        for (var index = 0; index < services.Count; index++)
        {
            ledger.Pass(services[index].Id, Round(totals[index]), targets[index], step: 1);
        }

        return ledger.Result();
    }

    private static decimal Round(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);

    private static List<CascadeCenter> Services(IReadOnlyList<CascadeCenter> centers) =>
        [.. centers.Where(c => !string.Equals(c.Category, CostCenterCategories.ProductionDirect, StringComparison.Ordinal)).OrderBy(c => c.Order).ThenBy(c => c.Id)];

    private static List<(Guid Id, decimal Weight)> Targets(
        Guid source, IReadOnlyList<CascadeCenter> centers, IReadOnlyDictionary<(Guid Source, Guid Target), decimal> weights, HashSet<Guid>? excluded)
    {
        var targets = new List<(Guid Id, decimal Weight)>();
        foreach (var id in centers.Select(c => c.Id))
        {
            if (id != source && excluded?.Contains(id) != true && weights.TryGetValue((source, id), out var weight) && weight > 0m)
            {
                targets.Add((id, weight));
            }
        }

        return targets;
    }

    private static decimal[] Totals(List<CascadeCenter> services, List<List<(Guid Id, decimal Weight)>> targets)
    {
        var count = services.Count;
        var matrix = new decimal[count][];
        var primary = new decimal[count];
        var sums = targets.ConvertAll(t => t.Sum(x => x.Weight));
        for (var row = 0; row < count; row++)
        {
            matrix[row] = new decimal[count];
            matrix[row][row] = 1m;
            primary[row] = services[row].Primary;
            var receiver = services[row].Id;
            for (var column = 0; column < count; column++)
            {
                var weight = targets[column].Where(t => t.Id == receiver).Sum(t => t.Weight);
                if (weight > 0m)
                {
                    matrix[row][column] -= weight / sums[column];
                }
            }
        }

        return LinearSystemSolver.Solve(matrix, primary);
    }
}
