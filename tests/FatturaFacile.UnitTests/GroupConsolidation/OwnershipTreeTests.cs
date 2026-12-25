// <copyright file="OwnershipTreeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.GroupConsolidation;
using FatturaFacile.Domain.GroupConsolidation;

namespace FatturaFacile.UnitTests.GroupConsolidation;

/// <summary>Tests of the ownership structure.</summary>
public sealed class OwnershipTreeTests
{
    /// <summary>The effective share is the product of the chain.</summary>
    [Fact]
    public void Effective_MultipliesTheChain()
    {
        var holding = Node(parent: null, 100m);
        var sub = Node(holding.Id, 80m);
        var leaf = Node(sub.Id, 50m);
        var tree = new OwnershipTree([holding, sub, leaf]);

        Assert.Equal(100m, tree.Effective(holding.Id));
        Assert.Equal(40m, tree.Effective(leaf.Id));
        Assert.Empty(tree.Issues());
        Assert.False(tree.HasCycle(leaf.Id));
    }

    /// <summary>The structural problems are reported.</summary>
    [Fact]
    public void Issues_ReportRootsOrphansAndPercentages()
    {
        var first = Node(parent: null, 100m);
        var second = Node(parent: null, 100m);
        var orphan = Node(Guid.NewGuid(), 0m);

        var codes = new OwnershipTree([first, second, orphan]).Issues().Select(i => i.Code).ToList();

        Assert.Equal(["multiple_holdings", "orphan_parent", "invalid_direct_percentage"], codes);
        Assert.Equal("missing_holding", Assert.Single(new OwnershipTree([]).Issues()).Code);
    }

    /// <summary>A cycle is reported and does not hang the walks.</summary>
    [Fact]
    public void Cycle_IsDetected()
    {
        var first = Node(parent: null, 100m);
        var second = Node(first.Id, 100m);
        first.ParentNodeId = second.Id;
        var tree = new OwnershipTree([first, second]);

        Assert.True(tree.HasCycle(first.Id));
        Assert.Contains(tree.Issues(), i => string.Equals(i.Code, "ownership_cycle", StringComparison.Ordinal));
        Assert.Single(tree.Build([View(first), View(second)]));
    }

    /// <summary>A chain longer than the limit is reported.</summary>
    [Fact]
    public void Issues_ReportALongChain()
    {
        List<OwnershipNode> nodes = [Node(parent: null, 100m)];
        for (var level = 0; level < OwnershipTree.MaxDepth; level++)
        {
            nodes.Add(Node(nodes[^1].Id, 100m));
        }

        Assert.Equal("ownership_too_deep", Assert.Single(new OwnershipTree(nodes).Issues()).Code);
    }

    /// <summary>The views are nested under their parents.</summary>
    [Fact]
    public void Build_NestsTheSubsidiaries()
    {
        var holding = Node(parent: null, 100m);
        var sub = Node(holding.Id, 60m);

        var roots = new OwnershipTree([holding, sub]).Build([View(holding), View(sub)]);

        Assert.Equal(sub.Id, Assert.Single(Assert.Single(roots).Children!).Id);
    }

    private static OwnershipNode Node(Guid? parent, decimal direct) => new() { ParentNodeId = parent, DirectOwnershipPct = direct };

    private static NodeDto View(OwnershipNode node) => new() { Id = node.Id, ParentNodeId = node.ParentNodeId };
}
