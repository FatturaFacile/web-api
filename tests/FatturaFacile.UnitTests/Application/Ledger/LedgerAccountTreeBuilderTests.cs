// <copyright file="LedgerAccountTreeBuilderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Accounts;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class LedgerAccountTreeBuilderTests
{
    private static readonly Guid RootId = Guid.NewGuid();
    private static readonly Guid ChildId = Guid.NewGuid();
    private static readonly Guid LeafId = Guid.NewGuid();

    [Fact]
    public void Build_NestsTheNodesUnderTheirParents()
    {
        var (roots, depth) = LedgerAccountTreeBuilder.Build(Flat(), search: null, storedMaxDepth: 0);

        var root = Assert.Single(roots);
        Assert.Equal("1", root.AccountCode);
        var child = Assert.Single(root.Children);
        Assert.Equal(2, child.Level);
        Assert.Equal("100", Assert.Single(child.Children).AccountCode);
        Assert.Equal(3, depth);
    }

    [Fact]
    public void Build_KeepsTheStoredDepthWhenItIsDeeper()
    {
        var (_, depth) = LedgerAccountTreeBuilder.Build(Flat(), search: null, storedMaxDepth: 7);

        Assert.Equal(7, depth);
    }

    [Fact]
    public void Build_KeepsTheMatchesAndTheirAncestors()
    {
        var (roots, _) = LedgerAccountTreeBuilder.Build(Flat(), " 100 ", storedMaxDepth: 0);

        Assert.Equal("100", Assert.Single(Assert.Single(Assert.Single(roots).Children).Children).AccountCode);
    }

    [Theory]
    [InlineData("cash")]
    [InlineData("OR 959")]
    public void Build_SearchesTheNameAndTheStatutoryCode(string search)
    {
        var (roots, _) = LedgerAccountTreeBuilder.Build(Flat(), search, storedMaxDepth: 0);

        Assert.NotEmpty(roots);
    }

    [Fact]
    public void Build_DropsTheBranchesWithoutMatches()
    {
        var (roots, _) = LedgerAccountTreeBuilder.Build(Flat(), "nothing", storedMaxDepth: 0);

        Assert.Empty(roots);
    }

    [Fact]
    public void Build_PromotesOrphansWhoseParentIsMissing()
    {
        var orphan = Node(Guid.NewGuid(), "9", Guid.NewGuid(), 4);

        var (roots, _) = LedgerAccountTreeBuilder.Build([orphan], search: null, storedMaxDepth: 0);

        Assert.Equal("9", Assert.Single(roots).AccountCode);
    }

    [Fact]
    public void Build_IgnoresDuplicateIds()
    {
        var node = Node(RootId, "1", null, 1);

        var (roots, _) = LedgerAccountTreeBuilder.Build([node, node], search: null, storedMaxDepth: 0);

        Assert.Single(roots);
    }

    [Fact]
    public void Build_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => LedgerAccountTreeBuilder.Build(null!, null, 0));

    [Fact]
    public void Meta_ListsTheCountersAndTheCopy()
    {
        var meta = new LedgerAccountTreeMetaDto(3, 2, 1, 4, ["ch_kmu_pme"], new Dictionary<string, string>(StringComparer.Ordinal) { ["title"] = "T" });

        var map = meta.ToMeta();

        Assert.Equal(3, map["total_accounts"]);
        Assert.Equal(2, map["postable_accounts"]);
        Assert.Equal(1, map["active_accounts"]);
        Assert.Equal(4, map["max_depth"]);
        Assert.Equal(["ch_kmu_pme"], (IReadOnlyList<string>)map["standards"]!);
        Assert.Equal("T", ((IReadOnlyDictionary<string, string>)map["ui_copy"]!)["title"]);
    }

    private static LedgerAccountTreeNodeDto Node(Guid id, string code, Guid? parent, int level) => new(
        id, code, "Cash " + code, null, "asset", "debit", parent, level, code, null, null, null, null, false, [], true, true, false, true, null, string.Equals(code, "100", StringComparison.Ordinal) ? "OR 959" : null, null, null, 0, 0, false, []);

    private static List<LedgerAccountTreeNodeDto> Flat() =>
    [
        Node(RootId, "1", null, 1),
        Node(ChildId, "10", RootId, 2),
        Node(LeafId, "100", ChildId, 3),
    ];
}
