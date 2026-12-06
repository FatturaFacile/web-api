// <copyright file="DecideProcurementOrderCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class DecideProcurementOrderCommandValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public void Limits_MatchTheContract() => Assert.Equal((1000, 2000), (DecideProcurementOrderCommandValidator.ReasonMaxLength, DecideProcurementOrderCommandValidator.NotesMaxLength));

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Decide_AcceptsAnEmptyDecision(bool approve)
    {
        var errors = await ValidateAsync(approve, new PurchaseOrderDecisionInput());

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Decide_AcceptsTextsAtTheMaximumLength()
    {
        var input = new PurchaseOrderDecisionInput { Reason = Opt.S(new string('r', 1000)), Notes = Opt.S(new string('n', 2000)) };

        var errors = await ValidateAsync(approve: false, input);

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Decide_AcceptsNullTexts()
    {
        var errors = await ValidateAsync(approve: true, new PurchaseOrderDecisionInput { Reason = Opt.S(null), Notes = Opt.S(null) });

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Decide_RejectsAReasonOfMoreThanOneThousandCharacters()
    {
        var errors = await ValidateAsync(approve: false, new PurchaseOrderDecisionInput { Reason = Opt.S(new string('r', 1001)) });

        Assert.Equal(["The reason field must not be greater than 1000 characters."], errors["reason"]);
    }

    [Fact]
    public async Task Decide_RejectsNotesOfMoreThanTwoThousandCharacters()
    {
        var errors = await ValidateAsync(approve: true, new PurchaseOrderDecisionInput { Notes = Opt.S(new string('n', 2001)) });

        Assert.Equal(["The notes field must not be greater than 2000 characters."], errors["notes"]);
    }

    private Task<IReadOnlyDictionary<string, string[]>> ValidateAsync(bool approve, PurchaseOrderDecisionInput input) =>
        _harness.ValidateAsync(new DecideProcurementOrderCommand(Guid.NewGuid(), approve, input));
}
