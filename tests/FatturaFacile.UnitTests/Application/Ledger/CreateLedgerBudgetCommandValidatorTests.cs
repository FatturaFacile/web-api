// <copyright file="CreateLedgerBudgetCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Budgets;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CreateLedgerBudgetCommandValidatorTests
{
    private readonly BudgetHarness _harness = new();

    [Fact]
    public async Task Validate_AcceptsACompleteCommand() =>
        Assert.Empty(Properties(await Validator().ValidateAsync(Valid())));

    [Fact]
    public async Task Validate_RequiresTheYearAndTheName()
    {
        var result = await Validator().ValidateAsync(new CreateLedgerBudgetCommand());

        Assert.Equal(["fiscal_year_id", "name"], Properties(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The fiscal year id field is required.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The name field is required.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Validate_RejectsAnUnknownYear()
    {
        var result = await Validator().ValidateAsync(Valid() with { FiscalYearId = Guid.NewGuid() });

        Assert.Equal(["fiscal_year_id"], Properties(result));
        Assert.Equal("The selected fiscal year id is invalid.", result.Errors[0].ErrorMessage);
    }

    [Fact]
    public async Task Validate_KeepsTheNameAndTheNotesWithinTheirLimits()
    {
        var result = await Validator().ValidateAsync(Valid() with { Name = new string('x', LedgerBudget.NameMaxLength + 1), Notes = new string('x', LedgerBudget.NotesMaxLength + 1) });

        Assert.Equal(["name", "notes"], Properties(result));
    }

    [Fact]
    public async Task Validate_TheNameIsUniqueWithinTheFiscalYearOnly()
    {
        _ = _harness.AddBudget("Plan");
        var otherYear = _harness.Ledger.AddCalendarYear(2027);

        var duplicate = await Validator().ValidateAsync(Valid());
        var elsewhere = await Validator().ValidateAsync(Valid() with { FiscalYearId = otherYear.Id });

        Assert.Equal(["name"], Properties(duplicate));
        Assert.Equal(BudgetErrors.NameTakenMessage, duplicate.Errors[0].ErrorMessage);
        Assert.Empty(Properties(elsewhere));
    }

    private static List<string> Properties(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private CreateLedgerBudgetCommandValidator Validator() => new(_harness.Ledger.FiscalYears, _harness.Budgets);

    private CreateLedgerBudgetCommand Valid() => new() { FiscalYearId = _harness.Journals.Year.Id, Name = "Plan" };
}
