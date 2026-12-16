// <copyright file="JointCostAllocator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ManufacturingCosting.Common;

namespace FatturaFacile.Application.ManufacturingCosting.Rollup;

/// <summary>
/// Splits the joint cost of one base quantity: by-products are credited first at their net realizable value, what is left is shared between
/// the main product and the co-products by their method; fixed percentages are taken first.
/// </summary>
public static class JointCostAllocator
{
    /// <summary>Allocates the joint cost.</summary>
    /// <param name="jointCost">The joint cost of the base quantity.</param>
    /// <param name="outputs">The outputs, the main product included.</param>
    /// <returns>The share of every output.</returns>
    public static IReadOnlyDictionary<Guid, JointCostShare> Allocate(decimal jointCost, IReadOnlyList<JointCostOutput> outputs)
    {
        ArgumentNullException.ThrowIfNull(outputs);
        var joint = Round(Math.Max(jointCost, 0m));
        var result = new Dictionary<Guid, JointCostShare>();
        var credit = 0m;
        foreach (var output in outputs.Where(IsByProduct))
        {
            var recovered = Round(Math.Max(NetRealizableUnit(output) * output.Quantity, 0m));
            credit += recovered;
            result[output.ItemId] = new JointCostShare(output.ProductType, 0m, 0m, 0m, recovered);
        }

        // A credit above the joint cost cannot make the main product cost negative.
        var net = Round(joint - Math.Min(credit, joint));
        var participants = outputs.Where(o => !IsByProduct(o)).ToList();
        var shares = Shares(participants);
        foreach (var output in participants)
        {
            var share = shares[output.ItemId];
            var allocated = Round(net * share / 100m);
            result[output.ItemId] = new JointCostShare(output.ProductType, Math.Round(share, 4, MidpointRounding.AwayFromZero), allocated, PerUnit(allocated, output), 0m);
        }

        // The rounding difference goes to the main product.
        var difference = net - participants.Sum(o => result[o.ItemId].AllocatedCost);
        if (difference != 0m && participants.Find(IsMain) is { } main)
        {
            var allocated = Round(result[main.ItemId].AllocatedCost + difference);
            result[main.ItemId] = result[main.ItemId] with { AllocatedCost = allocated, UnitCost = PerUnit(allocated, main) };
        }

        return result;
    }

    private static Dictionary<Guid, decimal> Shares(List<JointCostOutput> participants)
    {
        var shares = participants.Where(IsFixed).ToDictionary(o => o.ItemId, o => o.FixedPercentage!.Value);
        var remaining = Math.Max(100m - shares.Values.Sum(), 0m);
        var variable = participants.Where(o => !IsFixed(o)).ToList();
        if (variable.Count == 0)
        {
            // Only fixed percentages: the main product carries what the co-products do not.
            if (participants.Find(IsMain) is { } main)
            {
                shares[main.ItemId] += remaining;
                return shares;
            }

            var sum = shares.Values.Sum();
            return sum > 0m ? shares.ToDictionary(s => s.Key, s => s.Value * 100m / sum) : shares;
        }

        var bases = variable.ToDictionary(o => o.ItemId, o => Math.Max(Basis(o), 0m));
        var total = bases.Values.Sum();
        foreach (var output in variable)
        {
            shares[output.ItemId] = total > 0m ? remaining * bases[output.ItemId] / total : remaining / variable.Count;
        }

        return shares;
    }

    private static decimal Basis(JointCostOutput output) => output.Method switch
    {
        CostingContract.RelativeSalesValue => output.SalesPrice * output.Quantity,
        CostingContract.NetRealizableValue => NetRealizableUnit(output) * output.Quantity,
        CostingContract.PhysicalQuantity => (output.PhysicalBasis > 0m ? output.PhysicalBasis : 1m) * output.Quantity,
        _ => 0m,
    };

    private static decimal NetRealizableUnit(JointCostOutput output) => output.SalesPrice - output.FurtherCost - output.SellingCost;

    private static decimal PerUnit(decimal allocated, JointCostOutput output) => Round(allocated / (output.Quantity > 0m ? output.Quantity : 1m));

    private static bool IsByProduct(JointCostOutput output) => string.Equals(output.ProductType, CostingContract.ByProduct, StringComparison.Ordinal);

    private static bool IsMain(JointCostOutput output) => string.Equals(output.ProductType, CostingContract.MainProduct, StringComparison.Ordinal);

    private static bool IsFixed(JointCostOutput output) =>
        output.FixedPercentage is not null && string.Equals(output.Method, CostingContract.FixedPercentage, StringComparison.Ordinal);

    private static decimal Round(decimal value) => Math.Round(value, 6, MidpointRounding.AwayFromZero);
}
