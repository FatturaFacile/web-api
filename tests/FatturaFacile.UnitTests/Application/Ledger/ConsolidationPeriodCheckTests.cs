// <copyright file="ConsolidationPeriodCheckTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ConsolidationPeriodCheckTests
{
    private readonly ConsolidationRunFixtures _fixtures = new();

    [Fact]
    public async Task ExistsOrGroupMissingAsync_IsTrueForAKnownPeriod()
    {
        var group = _fixtures.Harness.AddGroup();

        Assert.True(await Check().ExistsOrGroupMissingAsync(group.Id, _fixtures.Period.Id, CancellationToken.None));
    }

    [Fact]
    public async Task ExistsOrGroupMissingAsync_IsFalseForAnUnknownOrMissingPeriodOfAKnownGroup()
    {
        var group = _fixtures.Harness.AddGroup();

        Assert.False(await Check().ExistsOrGroupMissingAsync(group.Id, Guid.NewGuid(), CancellationToken.None));
        Assert.False(await Check().ExistsOrGroupMissingAsync(group.Id, fiscalPeriodId: null, CancellationToken.None));
    }

    [Fact]
    public async Task ExistsOrGroupMissingAsync_IsTrueWhenTheGroupDoesNotExist() =>
        Assert.True(await Check().ExistsOrGroupMissingAsync(Guid.NewGuid(), Guid.NewGuid(), CancellationToken.None));

    private ConsolidationPeriodCheck Check() => new(_fixtures.Harness.Groups, _fixtures.Periods);
}
