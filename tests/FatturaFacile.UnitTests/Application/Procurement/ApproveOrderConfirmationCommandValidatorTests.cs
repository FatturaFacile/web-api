// <copyright file="ApproveOrderConfirmationCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ApproveOrderConfirmationCommandValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public void Limit_MatchesTheContract() => Assert.Equal(2000, ApproveOrderConfirmationCommandValidator.NotesMaxLength);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Checked")]
    public async Task Validate_AcceptsOptionalNotes(string? notes)
    {
        var errors = await Validate(notes);

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Validate_AcceptsNotesAtTheMaximumLength()
    {
        var errors = await Validate(new string('n', 2000));

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Validate_RejectsNotesOfMoreThanTwoThousandCharacters()
    {
        var errors = await Validate(new string('n', 2001));

        Assert.Equal(["The notes field must not be greater than 2000 characters."], errors["notes"]);
    }

    private Task<IReadOnlyDictionary<string, string[]>> Validate(string? notes) =>
        _harness.ValidateAsync(new ApproveOrderConfirmationCommand(Guid.NewGuid(), Guid.NewGuid(), ApplyPrice: true, notes));
}
