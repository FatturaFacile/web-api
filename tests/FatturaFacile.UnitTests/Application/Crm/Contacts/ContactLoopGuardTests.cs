// <copyright file="ContactLoopGuardTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Contacts;
using FatturaFacile.Domain.Crm;
using FatturaFacile.UnitTests.TestDoubles;
using static FatturaFacile.UnitTests.TestDoubles.CrmFixtures;

namespace FatturaFacile.UnitTests.Application.Crm.Contacts;

public sealed class ContactLoopGuardTests
{
    private readonly InMemoryRepository<Contact> _contacts = new();

    [Fact]
    public async Task WouldLoop_DetectsSelfDescendantsAndUnrelatedParents()
    {
        var root = Contact("Root");
        var child = Contact("Child", parent: root.Id);
        var grandChild = Contact("Grand", parent: child.Id);
        var other = Contact("Other");
        foreach (var c in new[] { root, child, grandChild, other })
        {
            _contacts.Items.Add(c);
        }

        var guard = new ContactLoopGuard(_contacts);

        Assert.True(await guard.WouldLoopAsync(root.Id, root.Id, CancellationToken.None));
        Assert.True(await guard.WouldLoopAsync(root.Id, grandChild.Id, CancellationToken.None));
        Assert.False(await guard.WouldLoopAsync(grandChild.Id, root.Id, CancellationToken.None));
        Assert.False(await guard.WouldLoopAsync(root.Id, other.Id, CancellationToken.None));
        Assert.False(await guard.WouldLoopAsync(root.Id, Guid.NewGuid(), CancellationToken.None));
    }

    [Fact]
    public async Task WouldLoop_TooDeepChains_AreTreatedAsLoops()
    {
        var previous = Contact("Level 0");
        _contacts.Items.Add(previous);
        for (var level = 1; level <= ContactLoopGuard.MaxDepth + 1; level++)
        {
            previous = Contact("Level " + level.ToString(System.Globalization.CultureInfo.InvariantCulture), parent: previous.Id);
            _contacts.Items.Add(previous);
        }

        var result = await new ContactLoopGuard(_contacts).WouldLoopAsync(Guid.NewGuid(), previous.Id, CancellationToken.None);

        Assert.True(result);
    }
}
