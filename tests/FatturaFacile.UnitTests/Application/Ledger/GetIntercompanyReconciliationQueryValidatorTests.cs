// <copyright file="GetIntercompanyReconciliationQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetIntercompanyReconciliationQueryValidatorTests
{
    private readonly ConsolidationRunFixtures _fixtures = new();

    [Fact]
    public async Task Validate_AcceptsAKnownPeriod()
    {
        var group = _fixtures.Harness.AddGroup();

        var result = await Validator().ValidateAsync(new GetIntercompanyReconciliationQuery(group.Id) { FiscalPeriodId = _fixtures.Period.Id });

        Assert.Empty(Properties(result));
    }

    [Fact]
    public async Task Validate_RequiresThePeriod()
    {
        var group = _fixtures.Harness.AddGroup();

        var result = await Validator().ValidateAsync(new GetIntercompanyReconciliationQuery(group.Id));

        Assert.Equal(["fiscal_period_id"], Properties(result));
        Assert.Equal("The fiscal period id field is required.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task Validate_RejectsAnUnknownPeriod()
    {
        var group = _fixtures.Harness.AddGroup();

        var result = await Validator().ValidateAsync(new GetIntercompanyReconciliationQuery(group.Id) { FiscalPeriodId = Guid.NewGuid() });

        Assert.Equal(ConsolidationErrors.PeriodInvalidMessage, Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task Validate_LeavesAMissingGroupToTheHandler()
    {
        var result = await Validator().ValidateAsync(new GetIntercompanyReconciliationQuery(Guid.NewGuid()) { FiscalPeriodId = Guid.NewGuid() });

        Assert.Empty(Properties(result));
    }

    [Fact]
    public void Constructor_RejectsANullCheck() =>
        Assert.Throws<ArgumentNullException>(() => new GetIntercompanyReconciliationQueryValidator(null!));

    private static List<string> Properties(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private GetIntercompanyReconciliationQueryValidator Validator() => new(new ConsolidationPeriodCheck(_fixtures.Harness.Groups, _fixtures.Periods));
}
