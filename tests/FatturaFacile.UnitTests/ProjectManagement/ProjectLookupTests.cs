// <copyright file="ProjectLookupTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.ProjectManagement;

/// <summary>Tests the read-only project port that the other modules use.</summary>
public sealed class ProjectLookupTests
{
    private static readonly PrjProject Alpha = new() { ProjectNumber = "P-1", Name = "Alpha" };
    private static readonly PrjProject Beta = new() { ProjectNumber = "P-2", Name = "Beta" };

    [Fact]
    public async Task ExistsAsync_ReadsTheProjectsOfTheCompany()
    {
        var lookup = new ProjectLookup(new InMemoryRepository<PrjProject>(Alpha));

        Assert.True(await lookup.ExistsAsync(Alpha.Id, CancellationToken.None));
        Assert.False(await lookup.ExistsAsync(Guid.NewGuid(), CancellationToken.None));
    }

    [Fact]
    public async Task LabelsAsync_GivesNumberAndNameOfTheProjectsThatExist()
    {
        var lookup = new ProjectLookup(new InMemoryRepository<PrjProject>(Alpha, Beta));

        var labels = await lookup.LabelsAsync([Alpha.Id, Alpha.Id, Guid.NewGuid()], CancellationToken.None);
        var none = await lookup.LabelsAsync([], CancellationToken.None);

        Assert.Equal(new ProjectLabel("P-1", "Alpha"), Assert.Single(labels).Value);
        Assert.Empty(none);
        await Assert.ThrowsAsync<ArgumentNullException>(() => lookup.LabelsAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task IdsByNumberAsync_ResolvesTheNumbersAndKeepsTheFirstOfADuplicate()
    {
        var twin = new PrjProject { ProjectNumber = "P-1", Name = "Twin" };
        var lookup = new ProjectLookup(new InMemoryRepository<PrjProject>(Alpha, twin, Beta));

        var found = await lookup.IdsByNumberAsync(["P-1", "P-1", "P-9"], CancellationToken.None);
        var none = await lookup.IdsByNumberAsync([], CancellationToken.None);

        Assert.Equal(Alpha.Id, Assert.Single(found).Value);
        Assert.Empty(none);
        await Assert.ThrowsAsync<ArgumentNullException>(() => lookup.IdsByNumberAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task StubProjectLookup_AcceptsEveryProjectUntilItIsRestricted()
    {
        var stub = new StubProjectLookup();
        var known = stub.Add("P-7", "Seven");

        Assert.True(await stub.ExistsAsync(Guid.NewGuid(), CancellationToken.None));
        stub.AcceptAll = false;
        Assert.True(await stub.ExistsAsync(known, CancellationToken.None));
        Assert.False(await stub.ExistsAsync(Guid.NewGuid(), CancellationToken.None));
        Assert.Equal("Seven", (await stub.LabelsAsync([known], CancellationToken.None))[known].Name);
        Assert.Equal(known, (await stub.IdsByNumberAsync(["P-7"], CancellationToken.None))["P-7"]);
        await Assert.ThrowsAsync<ArgumentNullException>(() => stub.LabelsAsync(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => stub.IdsByNumberAsync(null!, CancellationToken.None));
    }
}
