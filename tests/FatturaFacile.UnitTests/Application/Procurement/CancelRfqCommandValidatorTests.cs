// <copyright file="CancelRfqCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class CancelRfqCommandValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Theory]
    [InlineData(null)]
    [InlineData("Budget frozen")]
    public async Task Validate_AcceptsAMissingOrShortReason(string? reason)
    {
        var errors = await _harness.ValidateAsync(new CancelRfqCommand(Guid.NewGuid(), reason));

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Validate_AcceptsAReasonAtTheLimit()
    {
        var errors = await _harness.ValidateAsync(new CancelRfqCommand(Guid.NewGuid(), new string('r', 1000)));

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Validate_RejectsAReasonOverTheLimit()
    {
        var errors = await _harness.ValidateAsync(new CancelRfqCommand(Guid.NewGuid(), new string('r', 1001)));

        Assert.Equal(["The reason field must not be greater than 1000 characters."], errors["reason"]);
    }
}
