// <copyright file="GrIrClosingValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.GrIrClosings;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GrIrClosingValidatorsTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Theory]
    [InlineData("2026-11")]
    [InlineData("2028-02")]
    public async Task Period_AValidMonthPassesOnPreviewAndRun(string period)
    {
        Assert.Empty(await _harness.ValidateAsync(new PreviewGrIrClosingQuery(period)));
        Assert.Empty(await _harness.ValidateAsync(new RunGrIrClosingCommand(period)));
    }

    [Theory]
    [InlineData(null, "The period field is required.")]
    [InlineData("", "The period field is required.")]
    [InlineData("2026-13", "The period field must match the format Y-m.")]
    [InlineData("2026-1", "The period field must match the format Y-m.")]
    [InlineData("2026/11", "The period field must match the format Y-m.")]
    public async Task Period_AMissingOrMalformedMonthIsRefusedOnPreviewAndRun(string? period, string message)
    {
        var preview = await _harness.ValidateAsync(new PreviewGrIrClosingQuery(period));
        var run = await _harness.ValidateAsync(new RunGrIrClosingCommand(period));

        Assert.Equal([message], preview["period"]);
        Assert.Equal([message], run["period"]);
    }

    [Fact]
    public async Task Reverse_AnEmptyRequestIsValid() =>
        Assert.Empty(await _harness.ValidateAsync(new ReverseGrIrClosingCommand(Guid.NewGuid(), null, null)));

    [Fact]
    public async Task Reverse_TheReasonMayHaveFiveHundredCharacters() =>
        Assert.Empty(await _harness.ValidateAsync(new ReverseGrIrClosingCommand(Guid.NewGuid(), new string('x', ReverseGrIrClosingCommandValidator.ReasonMaxLength), null)));

    [Fact]
    public async Task Reverse_AReasonBeyondFiveHundredCharactersIsRefused()
    {
        var errors = await _harness.ValidateAsync(new ReverseGrIrClosingCommand(Guid.NewGuid(), new string('x', 501), null));

        Assert.Equal(["The reason field must not be greater than 500 characters."], errors["reason"]);
    }
}
