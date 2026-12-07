// <copyright file="GetConsolidationGoodwillScheduleQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetConsolidationGoodwillScheduleQueryHandlerTests
{
    private readonly ConsolidationRunFixtures _fixtures = new();

    private ConsolidationHarness Harness => _fixtures.Harness;

    [Fact]
    public async Task Handle_BuildsTheScheduleOfTheAcquisitionsUpToThePeriodOfTheRun()
    {
        var group = Harness.AddGroup();
        group.SetPolicies(ConsolidationVocabulary.KeepDifference, ConsolidationVocabulary.GoodwillStraightLine, ConsolidationVocabulary.FullYear, ConsolidationVocabulary.Historical, ConsolidationVocabulary.ConsolidationReserve);
        group.SetGoodwillAmortisationYears(10);
        var run = Harness.AddRun(group);
        var acquisition = new ConsolidationAcquisition(group.Id, Harness.Subsidiary.Id, new DateOnly(2025, 6, 1), 800m);
        acquisition.Describe(1000m, 100m, inputCurrency: null, expectedFutureCharges: null, provisionReleaseYears: null);
        Harness.Acquisitions.Items.Add(acquisition);
        _ = Harness.AddAcquisition(group, Harness.Subsidiary, new DateOnly(2027, 1, 1));

        var dto = await Handler().Handle(new GetConsolidationGoodwillScheduleQuery(run.Id), CancellationToken.None);

        Assert.Equal(run.Id, dto.RunId);
        Assert.Equal("200.0000", Assert.Single(dto.Acquisitions).Goodwill);
        Assert.Equal("200.0000", dto.TotalGoodwill);
    }

    [Fact]
    public async Task Handle_FailsForAnUnknownRun() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new GetConsolidationGoodwillScheduleQuery(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetConsolidationGoodwillScheduleQueryHandler Handler() => new(Harness.RunStore, Harness.Store, _fixtures.Loader);
}
