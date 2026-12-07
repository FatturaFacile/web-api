// <copyright file="SetLedgerBudgetLinesCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Budgets;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SetLedgerBudgetLinesCommandValidatorTests
{
    private readonly BudgetHarness _harness = new();

    [Fact]
    public async Task Validate_AcceptsCompleteLines()
    {
        var center = new CostCenter("CC-1", "Sales");
        _harness.Ledger.CostCenters.Items.Add(center);
        var lines = new[] { Line(), Line() with { CostCenterId = center.Id, PeriodNumber = 12, Amount = 1.2345m }, Line() with { PeriodNumber = 1 } };

        Assert.Empty(Properties(await Validator().ValidateAsync(With(lines))));
    }

    [Fact]
    public async Task Validate_RequiresAtLeastOneLine()
    {
        Assert.Equal(["lines"], Properties(await Validator().ValidateAsync(new SetLedgerBudgetLinesCommand())));
        Assert.Equal(["lines"], Properties(await Validator().ValidateAsync(With())));
    }

    [Fact]
    public async Task Validate_AcceptsAtMostTheMaximumNumberOfLines()
    {
        var max = Enumerable.Repeat(Line(), SetLedgerBudgetLinesCommandValidator.MaxLines).ToArray();
        var over = Enumerable.Repeat(Line(), SetLedgerBudgetLinesCommandValidator.MaxLines + 1).ToArray();

        Assert.Empty(Properties(await Validator().ValidateAsync(With(max))));
        var result = await Validator().ValidateAsync(With(over));
        Assert.Equal(["lines"], Properties(result));
        Assert.Equal("The lines field must not have more than 5000 items.", result.Errors[0].ErrorMessage);
    }

    [Fact]
    public async Task Validate_RequiresEveryFieldOfALine()
    {
        var result = await Validator().ValidateAsync(With(new LedgerBudgetLineInput(null, null, null, null)));

        Assert.Equal(["lines.0.account_id", "lines.0.amount", "lines.0.period_number"], Properties(result));
    }

    [Fact]
    public async Task Validate_RejectsUnknownReferencesAndFigures()
    {
        var bad = new LedgerBudgetLineInput(Guid.NewGuid(), Guid.NewGuid(), 13, 1.23456m);
        var zero = Line() with { PeriodNumber = 0 };

        var result = await Validator().ValidateAsync(With(bad, zero));

        Assert.Equal(["lines.0.account_id", "lines.0.amount", "lines.0.cost_center_id", "lines.0.period_number", "lines.1.period_number"], Properties(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The selected account id is invalid.", StringComparison.Ordinal));
    }

    private static List<string> Properties(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private static SetLedgerBudgetLinesCommand With(params LedgerBudgetLineInput[] lines) => new() { Lines = lines };

    private SetLedgerBudgetLinesCommandValidator Validator() => new(_harness.Ledger.Accounts, _harness.Ledger.CostCenters);

    private LedgerBudgetLineInput Line() => new(_harness.Revenue.Id, CostCenterId: null, 3, 100m);
}
