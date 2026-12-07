// <copyright file="ListConsolidationAcquisitionsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ListConsolidationAcquisitionsQueryHandlerTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task Handle_ListsTheAcquisitionsOfTheGroupOldestFirstWithTheirDetails()
    {
        var group = _harness.AddGroup();
        var late = _harness.AddAcquisition(group, _harness.Subsidiary, new DateOnly(2026, 6, 1));
        var early = _harness.AddAcquisition(group, _harness.Parent, new DateOnly(2025, 1, 1));
        _ = _harness.AddAdjustment(early, "2000");
        _ = _harness.AddImpairment(early, 2027);
        _ = _harness.AddImpairment(early, 2026);
        _ = _harness.AddAcquisition(_harness.AddGroup("Other"), _harness.Parent);

        var rows = await Handler().Handle(new ListConsolidationAcquisitionsQuery(group.Id), CancellationToken.None);

        Assert.Equal([early.Id, late.Id], rows.Select(r => r.Id));
        Assert.Equal("2025-01-01", rows[0].AcquisitionDate);
        Assert.Equal("2000", Assert.Single(rows[0].FairValueAdjustments).AccountCode);
        Assert.Equal([2026, 2027], rows[0].Impairments.Select(i => i.FiscalYear));
        Assert.Empty(rows[1].FairValueAdjustments);
        Assert.Empty(rows[1].Impairments);
    }

    [Fact]
    public async Task Handle_AGroupWithoutAcquisitionsGivesAnEmptyList()
    {
        var group = _harness.AddGroup();

        Assert.Empty(await Handler().Handle(new ListConsolidationAcquisitionsQuery(group.Id), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_AnUnknownGroupIsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new ListConsolidationAcquisitionsQuery(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private ListConsolidationAcquisitionsQueryHandler Handler() => new(_harness.Store, _harness.AcquisitionStore);
}
