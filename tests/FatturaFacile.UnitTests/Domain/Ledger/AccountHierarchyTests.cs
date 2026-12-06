// <copyright file="AccountHierarchyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class AccountHierarchyTests
{
    [Fact]
    public void CreatesCycle_DetectsASelfParent()
    {
        var id = Guid.NewGuid();

        Assert.True(AccountHierarchy.CreatesCycle(id, id, new Dictionary<Guid, Guid?>()));
    }

    [Fact]
    public void CreatesCycle_DetectsADescendantAsParent()
    {
        var root = Guid.NewGuid();
        var child = Guid.NewGuid();
        var parents = new Dictionary<Guid, Guid?> { [child] = root, [root] = null };

        Assert.True(AccountHierarchy.CreatesCycle(root, child, parents));
    }

    [Fact]
    public void CreatesCycle_AllowsAnUnrelatedParent()
    {
        var a = Guid.NewGuid();
        var b = Guid.NewGuid();
        var parents = new Dictionary<Guid, Guid?> { [b] = null };

        Assert.False(AccountHierarchy.CreatesCycle(a, b, parents));
    }

    [Fact]
    public void CreatesCycle_StopsOnAnExistingLoop()
    {
        var a = Guid.NewGuid();
        var b = Guid.NewGuid();
        var c = Guid.NewGuid();
        var parents = new Dictionary<Guid, Guid?> { [b] = c, [c] = b };

        Assert.False(AccountHierarchy.CreatesCycle(a, b, parents));
    }

    [Fact]
    public void CreatesCycle_RejectsNullParents() =>
        Assert.Throws<ArgumentNullException>(() => AccountHierarchy.CreatesCycle(Guid.NewGuid(), Guid.NewGuid(), null!));

    [Fact]
    public void RefreshSubtree_RecomputesEveryDescendant()
    {
        var root = NewAccount("1");
        var child = NewAccount("11");
        var grandChild = NewAccount("111");
        var other = NewAccount("2");
        child.PlaceUnder(root);
        grandChild.PlaceUnder(child);
        root.Recode("9");

        var refreshed = AccountHierarchy.RefreshSubtree(root, [root, child, grandChild, other]);

        Assert.Equal([child, grandChild], refreshed);
        Assert.Equal("9/11", child.HierarchyPath);
        Assert.Equal("9/11/111", grandChild.HierarchyPath);
        Assert.Equal(3, grandChild.Level);
        Assert.Equal("2", other.HierarchyPath);
    }

    [Fact]
    public void RefreshSubtree_SurvivesALoopInTheData()
    {
        var root = NewAccount("1");
        var child = NewAccount("11");
        child.PlaceUnder(root);
        root.PlaceUnder(child);

        var refreshed = AccountHierarchy.RefreshSubtree(root, [root, child]);

        Assert.Equal([child], refreshed);
    }

    [Fact]
    public void RefreshSubtree_RejectsNulls()
    {
        Assert.Throws<ArgumentNullException>(() => AccountHierarchy.RefreshSubtree(null!, []));
        Assert.Throws<ArgumentNullException>(() => AccountHierarchy.RefreshSubtree(NewAccount("1"), null!));
    }

    private static LedgerAccount NewAccount(string code) => new(code, code, LedgerAccountTypes.Asset, NormalBalances.Debit);
}
