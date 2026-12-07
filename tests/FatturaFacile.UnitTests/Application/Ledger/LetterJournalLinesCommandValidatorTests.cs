// <copyright file="LetterJournalLinesCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Letterings;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class LetterJournalLinesCommandValidatorTests
{
    private readonly LetterJournalLinesCommandValidator _validator = new();

    [Fact]
    public async Task Validate_AcceptsTwoDistinctIdentifiers() =>
        Assert.Empty(Properties(await _validator.ValidateAsync(Command(Guid.NewGuid().ToString("D"), Guid.NewGuid().ToString("D")))));

    [Fact]
    public async Task Validate_RequiresTheIdentifiers() =>
        Assert.Equal(["journal_line_ids"], Properties(await _validator.ValidateAsync(new LetterJournalLinesCommand())));

    [Fact]
    public async Task Validate_RequiresAtLeastTwoLines()
    {
        var result = await _validator.ValidateAsync(Command(Guid.NewGuid().ToString("D")));

        Assert.Equal("The journal line ids field must have at least 2 items.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task Validate_AllowsAtMostTwoHundredLines()
    {
        var ids = Enumerable.Range(0, LetterJournalLinesCommandValidator.MaxLines + 1).Select(_ => Guid.NewGuid().ToString("D")).ToArray();

        var result = await _validator.ValidateAsync(Command(ids));

        Assert.Equal("The journal line ids field must not have more than 200 items.", Assert.Single(result.Errors).ErrorMessage);
        Assert.Empty(Properties(await _validator.ValidateAsync(Command([.. ids.Take(LetterJournalLinesCommandValidator.MaxLines)]))));
    }

    [Fact]
    public async Task Validate_PointsAtTheMalformedAndTheDuplicateIdentifiers()
    {
        var duplicate = Guid.NewGuid().ToString("D");

        var result = await _validator.ValidateAsync(Command("not-a-uuid", duplicate, duplicate));

        Assert.Equal(["journal_line_ids.0", "journal_line_ids.2"], Properties(result));
        Assert.Contains(result.Errors, e => e.ErrorMessage.EndsWith("must be a valid UUID.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => e.ErrorMessage.EndsWith("has a duplicate value.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Validate_TheDashedFormatIsRequired() =>
        Assert.Equal(["journal_line_ids.0"], Properties(await _validator.ValidateAsync(Command(Guid.NewGuid().ToString("N"), Guid.NewGuid().ToString("D")))));

    private static List<string> Properties(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private static LetterJournalLinesCommand Command(params string[] ids) => new() { JournalLineIds = ids };
}
