// <copyright file="ConsolidationAcquisitionStoreTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ConsolidationAcquisitionStoreTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task GetAsync_ReturnsTheAcquisitionOrFailsWith404()
    {
        var acquisition = _harness.AddAcquisition(_harness.AddGroup(), _harness.Subsidiary);

        Assert.Same(acquisition, await _harness.AcquisitionStore.GetAsync(acquisition.Id, CancellationToken.None));
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.AcquisitionStore.GetAsync(Guid.NewGuid(), CancellationToken.None));
        Assert.Equal(ConsolidationErrors.AcquisitionNotFound, error.Code);
    }

    [Fact]
    public async Task ListAsync_ListsTheOldestFirstWithTheirOwnAdjustmentsAndImpairments()
    {
        var group = _harness.AddGroup();
        var later = _harness.AddAcquisition(group, _harness.Subsidiary, new DateOnly(2026, 6, 1));
        var earlier = _harness.AddAcquisition(group, _harness.Parent, new DateOnly(2025, 6, 1));
        _ = _harness.AddAcquisition(_harness.AddGroup("Other"), _harness.Outsider);
        _ = _harness.AddAdjustment(earlier, "B");
        _ = _harness.AddAdjustment(earlier, "A");
        _ = _harness.AddAdjustment(later, "C");
        _ = _harness.AddImpairment(earlier, 2027);
        _ = _harness.AddImpairment(earlier, 2026);

        var rows = await _harness.AcquisitionStore.ListAsync(group.Id, CancellationToken.None);

        Assert.Equal([earlier.Id, later.Id], rows.Select(r => r.Id));
        Assert.Equal(["A", "B"], rows[0].FairValueAdjustments.Select(a => a.AccountCode));
        Assert.Equal([2026, 2027], rows[0].Impairments.Select(i => i.FiscalYear));
        Assert.Equal(["C"], rows[1].FairValueAdjustments.Select(a => a.AccountCode));
        Assert.Empty(rows[1].Impairments);
    }

    [Fact]
    public async Task ListAsync_ReturnsNothingForAGroupWithoutAcquisitions() =>
        Assert.Empty(await _harness.AcquisitionStore.ListAsync(Guid.NewGuid(), CancellationToken.None));

    [Fact]
    public async Task PresentAsync_ShowsTheAcquisitionWithItsOwnRows()
    {
        var acquisition = _harness.AddAcquisition(_harness.AddGroup(), _harness.Subsidiary);
        var other = _harness.AddAcquisition(_harness.AddGroup("Other"), _harness.Outsider);
        _ = _harness.AddAdjustment(acquisition, "B");
        _ = _harness.AddAdjustment(acquisition, "A");
        _ = _harness.AddAdjustment(other, "Z");
        _ = _harness.AddImpairment(acquisition);
        _ = _harness.AddImpairment(other);

        var dto = await _harness.AcquisitionStore.PresentAsync(acquisition, CancellationToken.None);

        Assert.Equal(acquisition.Id, dto.Id);
        Assert.Equal(["A", "B"], dto.FairValueAdjustments.Select(a => a.AccountCode));
        Assert.Single(dto.Impairments);
    }

    [Fact]
    public async Task PresentAsync_RejectsANullAcquisition() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.AcquisitionStore.PresentAsync(null!, CancellationToken.None));
}
