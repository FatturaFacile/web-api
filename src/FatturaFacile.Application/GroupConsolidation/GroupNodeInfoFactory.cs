// <copyright file="GroupNodeInfoFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GroupConsolidation;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Presents the entities of a perimeter to the calculations.</summary>
public static class GroupNodeInfoFactory
{
    /// <summary>Creates the entities of a perimeter, ordered by code, with their effective shares.</summary>
    /// <param name="nodes">All the nodes of one perimeter.</param>
    /// <returns>The entities.</returns>
    public static IReadOnlyList<GroupNodeInfo> Create(IReadOnlyList<OwnershipNode> nodes)
    {
        ArgumentNullException.ThrowIfNull(nodes);
        var tree = new OwnershipTree(nodes);
        return [.. nodes.OrderBy(n => n.Code, StringComparer.Ordinal).Select(n => Create(n, tree))];
    }

    /// <summary>Creates one entity.</summary>
    /// <param name="node">The node.</param>
    /// <param name="tree">The structure of its perimeter.</param>
    /// <returns>The entity.</returns>
    public static GroupNodeInfo Create(OwnershipNode node, OwnershipTree tree)
    {
        ArgumentNullException.ThrowIfNull(node);
        ArgumentNullException.ThrowIfNull(tree);
        var effective = tree.Effective(node.Id);
        return new GroupNodeInfo
        {
            Id = node.Id,
            Name = node.Name,
            ParentId = node.ParentNodeId,
            Currency = node.FunctionalCurrency,
            DirectPct = node.DirectOwnershipPct,
            EffectivePct = effective,
            NciPct = Math.Max(0m, 100m - effective),
            Method = node.ConsolidationMethod,
            AcquisitionDate = node.AcquisitionDate,
            AcquisitionCost = node.AcquisitionCost,
            NetEquityAtAcquisition = node.NetEquityAtAcquisition,
            FairValueStepUp = node.FairValueStepup,
            GoodwillPolicy = node.GoodwillPolicy,
            GoodwillYears = node.GoodwillAmortizationYears,
            TaxRatePct = node.TaxRatePct,
        };
    }
}
