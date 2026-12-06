// <copyright file="AwardRfqCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class AwardRfqCommandValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Theory]
    [InlineData(null)]
    [InlineData("full")]
    public async Task Validate_AcceptsAFullAward(string? mode)
    {
        var errors = await _harness.ValidateAsync(new AwardRfqCommand(Guid.NewGuid()) { AwardMode = mode });

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Validate_RejectsAnUnknownMode()
    {
        var errors = await _harness.ValidateAsync(new AwardRfqCommand(Guid.NewGuid()) { AwardMode = "partial" });

        Assert.Equal(["The selected award mode is invalid."], errors["award_mode"]);
    }

    [Fact]
    public async Task Validate_RequiresTheLineAwardsOfASplitAward()
    {
        var errors = await _harness.ValidateAsync(new AwardRfqCommand(Guid.NewGuid()) { AwardMode = "split" });

        Assert.Equal(["The line awards field is required when award mode is split."], errors["line_awards"]);
    }

    [Fact]
    public async Task Validate_AcceptsASplitAward()
    {
        var errors = await _harness.ValidateAsync(new AwardRfqCommand(Guid.NewGuid()) { AwardMode = "split", LineAwards = [new RfqLineAward(Guid.NewGuid(), Guid.NewGuid())] });

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Validate_RejectsLineAwardsWithoutUuids()
    {
        var errors = await _harness.ValidateAsync(new AwardRfqCommand(Guid.NewGuid()) { AwardMode = "split", LineAwards = [new RfqLineAward(Guid.Empty, Guid.Empty)] });

        Assert.Equal(["line_awards.0.rfq_line_id", "line_awards.0.supplier_bid_line_id"], errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Validate_RejectsADeliveryDateInThePastAndLongNotes()
    {
        var errors = await _harness.ValidateAsync(new AwardRfqCommand(Guid.NewGuid()) { ExpectedDeliveryDate = new DateOnly(2026, 11, 30), Notes = new string('n', 2001) });

        Assert.Equal(["expected_delivery_date", "notes"], errors.Keys.Order(StringComparer.Ordinal));
    }
}
