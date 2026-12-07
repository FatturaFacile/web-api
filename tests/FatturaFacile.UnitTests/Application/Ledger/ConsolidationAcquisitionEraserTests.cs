// <copyright file="ConsolidationAcquisitionEraserTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ConsolidationAcquisitionEraserTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task RemoveAsync_RemovesTheAcquisitionWithItsAdjustmentsAndImpairmentsOnly()
    {
        var group = _harness.AddGroup();
        var acquisition = _harness.AddAcquisition(group, _harness.Subsidiary);
        var other = _harness.AddAcquisition(group, _harness.Parent);
        _ = _harness.AddAdjustment(acquisition);
        _ = _harness.AddImpairment(acquisition);
        var keptAdjustment = _harness.AddAdjustment(other);
        var keptImpairment = _harness.AddImpairment(other);

        await _harness.AcquisitionEraser.RemoveAsync(acquisition, CancellationToken.None);

        Assert.Equal([other], _harness.Acquisitions.Items);
        Assert.Equal([keptAdjustment], _harness.Adjustments.Items);
        Assert.Equal([keptImpairment], _harness.Impairments.Items);
    }

    [Fact]
    public async Task RemoveOfGroupAsync_RemovesEveryAcquisitionOfTheGroup()
    {
        var group = _harness.AddGroup();
        var first = _harness.AddAcquisition(group, _harness.Subsidiary);
        _ = _harness.AddAcquisition(group, _harness.Parent);
        var kept = _harness.AddAcquisition(_harness.AddGroup("Other"), _harness.Subsidiary);
        _ = _harness.AddAdjustment(first);
        var keptAdjustment = _harness.AddAdjustment(kept);

        await _harness.AcquisitionEraser.RemoveOfGroupAsync(group.Id, CancellationToken.None);

        Assert.Equal([kept], _harness.Acquisitions.Items);
        Assert.Equal([keptAdjustment], _harness.Adjustments.Items);
    }

    [Fact]
    public async Task RemoveOfMemberAsync_RemovesTheAcquisitionsOfTheCompanyInTheGroup()
    {
        var group = _harness.AddGroup();
        _ = _harness.AddAcquisition(group, _harness.Subsidiary);
        var keptCompany = _harness.AddAcquisition(group, _harness.Parent);
        var keptGroup = _harness.AddAcquisition(_harness.AddGroup("Other"), _harness.Subsidiary);

        await _harness.AcquisitionEraser.RemoveOfMemberAsync(group.Id, _harness.Subsidiary.Id, CancellationToken.None);

        Assert.Equal([keptCompany, keptGroup], _harness.Acquisitions.Items);
    }
}
