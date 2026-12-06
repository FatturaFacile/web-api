// <copyright file="RejectOrderConfirmationCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class RejectOrderConfirmationCommandValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public void Limits_MatchTheContract() =>
        Assert.Equal((3, 2000), (RejectOrderConfirmationCommandValidator.ReasonMinLength, RejectOrderConfirmationCommandValidator.ReasonMaxLength));

    [Theory]
    [InlineData("abc")]
    [InlineData("Price too high")]
    public async Task Validate_AcceptsAReasonOfTheAllowedLength(string reason)
    {
        var errors = await Validate(reason);

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Validate_AcceptsAReasonAtTheMaximumLength()
    {
        var errors = await Validate(new string('r', 2000));

        Assert.Empty(errors);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Validate_RequiresTheReason(string? reason)
    {
        var errors = await Validate(reason);

        Assert.Equal(["The reason field is required."], errors["reason"]);
    }

    [Fact]
    public async Task Validate_RejectsAReasonOfLessThanThreeCharacters()
    {
        var errors = await Validate("ab");

        Assert.Equal(["The reason field must be at least 3 characters."], errors["reason"]);
    }

    [Fact]
    public async Task Validate_RejectsAReasonOfMoreThanTwoThousandCharacters()
    {
        var errors = await Validate(new string('r', 2001));

        Assert.Equal(["The reason field must not be greater than 2000 characters."], errors["reason"]);
    }

    private Task<IReadOnlyDictionary<string, string[]>> Validate(string? reason) =>
        _harness.ValidateAsync(new RejectOrderConfirmationCommand(Guid.NewGuid(), Guid.NewGuid(), reason));
}
