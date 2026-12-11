// <copyright file="LotGraphNodeDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Traceability;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class LotGraphNodeDtoTests
{
    [Fact]
    public void MergeWith_KeepsTheRootAtLevelZero_AndKeepsWhatTheNewSightingDoesNotKnow()
    {
        var root = Node(LotGraphNodeDto.RootDirection, 0, sku: "SKU", sublabel: "first");

        var merged = root.MergeWith(Node("upstream", -2, quarantined: true));

        Assert.Equal(LotGraphNodeDto.RootDirection, merged.Direction);
        Assert.Equal(0, merged.Level);
        Assert.Equal("SKU", merged.Sku);
        Assert.Equal("first", merged.Sublabel);
        Assert.True(merged.IsQuarantined);
        Assert.Equal("blocked", merged.ComplianceStatus);
    }

    [Fact]
    public void MergeWith_LetsTheNewSightingMoveANodeThatIsNotTheRoot()
    {
        var merged = Node("upstream", -1, sku: "OLD").MergeWith(Node("downstream", 2, sku: "NEW"));

        Assert.Equal("downstream", merged.Direction);
        Assert.Equal(2, merged.Level);
        Assert.Equal("NEW", merged.Sku);
    }

    [Fact]
    public void MergeWith_RequiresTheOtherNode() => Assert.Throws<ArgumentNullException>(() => Node("upstream", 0).MergeWith(null!));

    private static LotGraphNodeDto Node(string direction, int level, string? sku = null, string? sublabel = null, bool quarantined = false) =>
        new()
        {
            Id = "lot:1",
            EntityId = "1",
            NodeType = "raw_lot",
            Direction = direction,
            Level = level,
            Label = "L",
            Sku = sku,
            Sublabel = sublabel,
            IsQuarantined = quarantined,
            ComplianceStatus = quarantined ? "blocked" : "released",
        };
}
