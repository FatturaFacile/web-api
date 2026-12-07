// <copyright file="GenerateAccrualReversalsCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GenerateAccrualReversalsCommandValidatorTests
{
    private readonly AccrualHarness _harness = new();

    [Fact]
    public async Task Validate_AcceptsAnEmptyCommandAndAKnownSelection()
    {
        var accrual = new Accrual(AccrualTypes.PrepaidExpense, "Stored", 10m, new DateOnly(2026, 11, 1), new DateOnly(2027, 2, 28), new DateOnly(2026, 12, 31), 120, 59, 5m, _harness.Expense.Id, _harness.Prepaid.Id, new DateOnly(2027, 1, 1));
        _harness.Journals.Accruals.Items.Add(accrual);
        var command = new GenerateAccrualReversalsCommand { FiscalYearId = _harness.Journals.Year.Id, Year = 2026, AccrualIds = [accrual.Id], ReversalDate = new DateOnly(2027, 1, 1) };

        Assert.Empty(Properties(await Validator().ValidateAsync(new GenerateAccrualReversalsCommand())));
        Assert.Empty(Properties(await Validator().ValidateAsync(command)));
    }

    [Fact]
    public async Task Validate_RejectsAnUnknownFiscalYearAndAYearOutOfRange()
    {
        Assert.Equal(["fiscal_year_id"], Properties(await Validator().ValidateAsync(new GenerateAccrualReversalsCommand { FiscalYearId = Guid.NewGuid() })));
        Assert.Equal(["year"], Properties(await Validator().ValidateAsync(new GenerateAccrualReversalsCommand { Year = 1800 })));
        Assert.Equal(["year"], Properties(await Validator().ValidateAsync(new GenerateAccrualReversalsCommand { Year = 2200 })));
    }

    [Fact]
    public async Task Validate_PointsAtTheUnknownAccrualOfTheSelection()
    {
        var result = await Validator().ValidateAsync(new GenerateAccrualReversalsCommand { AccrualIds = [Guid.NewGuid()] });

        var error = Assert.Single(result.Errors);
        Assert.Equal(("accrual_ids.0", "The selected accrual_ids.0 is invalid."), (error.PropertyName, error.ErrorMessage));
    }

    private static List<string> Properties(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private GenerateAccrualReversalsCommandValidator Validator() => new(_harness.Ledger.FiscalYears, _harness.Journals.Accruals);
}
