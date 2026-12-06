// <copyright file="ContactHierarchyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Crm.Insights;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;
using static FatturaFacile.UnitTests.TestDoubles.CrmFixtures;

namespace FatturaFacile.UnitTests.Application.Crm.Insights;

public sealed class ContactHierarchyTests
{
    private readonly InMemoryRepository<Contact> _contacts = new();

    [Fact]
    public async Task Handler_ReturnsAncestorsRootFirstAndTheDescendantTree()
    {
        var root = Contact("Root");
        var middle = Contact("Middle", parent: root.Id);
        var leafB = Contact("B leaf", parent: middle.Id);
        var leafA = Contact("A leaf", parent: middle.Id);
        var unrelated = Contact("Unrelated");
        foreach (var c in new[] { root, middle, leafB, leafA, unrelated })
        {
            _contacts.Items.Add(c);
        }

        var handler = new GetContactHierarchyQueryHandler(_contacts, new ContactHierarchyWalker(_contacts));

        var dto = await handler.Handle(new GetContactHierarchyQuery(middle.Id), CancellationToken.None);

        Assert.Equal([root.Id], dto.Ancestors.Select(a => a.Id));
        Assert.Equal(middle.Id, dto.Tree.Id);
        Assert.Equal(["A leaf", "B leaf"], dto.Tree.Children.Select(c => c.DisplayName));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetContactHierarchyQuery(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Walker_StopsAtMissingParentsCyclesAndTheDepthCap()
    {
        var orphan = Contact("Orphan", parent: Guid.NewGuid());
        var a = Contact("A");
        var b = Contact("B", parent: a.Id);
        a.SetParent(b.Id, "group");
        _contacts.Items.Add(orphan);
        _contacts.Items.Add(a);
        _contacts.Items.Add(b);
        var walker = new ContactHierarchyWalker(_contacts);

        Assert.Empty(await walker.AncestorsAsync(orphan, CancellationToken.None));
        Assert.Equal([b.Id], (await walker.AncestorsAsync(a, CancellationToken.None)).Select(c => c.Id));
        Assert.Equal([a.Id, b.Id], await walker.GroupIdsAsync(a, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => walker.AncestorsAsync(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => walker.TreeAsync(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => walker.GroupIdsAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Walker_LimitsTheDepthInBothDirections()
    {
        var chain = new List<Contact> { Contact("L0") };
        for (var level = 1; level <= ContactHierarchyWalker.MaxDepth + 3; level++)
        {
            chain.Add(Contact("L" + level.ToString(CultureInfo.InvariantCulture), parent: chain[^1].Id));
        }

        foreach (var c in chain)
        {
            _contacts.Items.Add(c);
        }

        var walker = new ContactHierarchyWalker(_contacts);

        var ancestors = await walker.AncestorsAsync(chain[^1], CancellationToken.None);
        var ids = await walker.GroupIdsAsync(chain[0], CancellationToken.None);

        Assert.Equal(ContactHierarchyWalker.MaxDepth, ancestors.Count);
        Assert.Equal(ContactHierarchyWalker.MaxDepth + 1, ids.Count);
    }
}
