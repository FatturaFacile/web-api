// <copyright file="CreateBillingPlanCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.BillingPlans;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;
using static FatturaFacile.UnitTests.TestDoubles.BillingPlanHarness;

namespace FatturaFacile.UnitTests.Application.Sales.BillingPlans;

public sealed class CreateBillingPlanCommandValidatorTests
{
    private readonly BillingPlanHarness _harness = new();
    private readonly SalesOrder _order;

    public CreateBillingPlanCommandValidatorTests()
    {
        _order = _harness.AddBillableOrder();
    }

    [Fact]
    public async Task Create_ByPercentageOrByAmount_IsValid()
    {
        Assert.True((await Validate(Command(Percent("A", 50m, Day(1))))).IsValid);
        Assert.True((await Validate(Command(Fixed("A", 10.5m, Day(1))))).IsValid);
        Assert.True((await Validate(Command(Percent("A", 100m, Day(1))))).IsValid);
        Assert.True((await Validate(Command(Percent(new string('x', BillingScheduleItem.NameMaxLength), 1m, Day(1))))).IsValid);
    }

    [Fact]
    public async Task Create_WithoutAnOrder_ReportsIt()
    {
        var command = new CreateBillingPlanCommand { Items = Set<IReadOnlyList<BillingPlanItemInput>?>([Percent("A", 50m, Day(1))]) };

        var result = await Validate(command);

        Assert.Equal(["sales_order_id"], Fields(result));
        Assert.Equal("The sales order id field is required.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task Create_WithANullOrder_ReportsIt()
    {
        var command = Command(Percent("A", 50m, Day(1))) with { SalesOrderId = Set<Guid?>(null) };

        Assert.Equal(["sales_order_id"], Fields(await Validate(command)));
    }

    [Fact]
    public async Task Create_ForAnUnknownOrder_ReportsIt()
    {
        var command = Command(Percent("A", 50m, Day(1))) with { SalesOrderId = Set<Guid?>(Guid.NewGuid()) };

        var result = await Validate(command);

        Assert.Equal(["sales_order_id"], Fields(result));
        Assert.Equal("The selected sales order id is invalid.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task Create_WithoutItems_ReportsThem()
    {
        var result = await Validate(new CreateBillingPlanCommand { SalesOrderId = Set<Guid?>(_order.Id) });

        Assert.Equal(["items"], Fields(result));
        Assert.Equal("The items field is required.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task Create_WithNullItems_ReportsThem()
    {
        var command = new CreateBillingPlanCommand { SalesOrderId = Set<Guid?>(_order.Id), Items = Set<IReadOnlyList<BillingPlanItemInput>?>(null) };

        Assert.Equal(["items"], Fields(await Validate(command)));
    }

    [Fact]
    public async Task Create_WithAnEmptyListOfItems_ReportsThem()
    {
        var result = await Validate(Command());

        Assert.Equal(["items"], Fields(result));
        Assert.Equal("The items field must have at least 1 items.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task Create_WithMoreItemsThanTheLimit_ReportsThem()
    {
        var items = Enumerable.Range(0, CreateBillingPlanCommandValidator.MaxItems + 1).Select(_ => Percent("A", 0.5m, Day(1))).ToArray();

        var result = await Validate(Command(items));

        Assert.Equal(["items"], Fields(result));
        Assert.Equal("The items field must not have more than 100 items.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task Create_TheLimitOfItems_IsValid()
    {
        var items = Enumerable.Range(0, CreateBillingPlanCommandValidator.MaxItems).Select(_ => Percent("A", 0.5m, Day(1))).ToArray();

        Assert.True((await Validate(Command(items))).IsValid);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Create_AnItemWithoutAName_ReportsIt(string? name)
    {
        var item = Percent("A", 50m, Day(1)) with { Name = Set(name) };

        var result = await Validate(Command(item));

        Assert.Equal(["items.0.name"], Fields(result));
        Assert.Equal("The items.0.name field is required.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task Create_AnItemWithoutAnyNameValue_ReportsIt()
    {
        var item = Percent("A", 50m, Day(1)) with { Name = default };

        Assert.Equal(["items.0.name"], Fields(await Validate(Command(item))));
    }

    [Fact]
    public async Task Create_AnItemWithATooLongName_ReportsIt()
    {
        var result = await Validate(Command(Percent("A", 50m, Day(1)), Percent(new string('x', BillingScheduleItem.NameMaxLength + 1), 10m, Day(2))));

        Assert.Equal(["items.1.name"], Fields(result));
        Assert.Equal("The items.1.name field must not be greater than 150 characters.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task Create_ATooLongNameIsMeasuredWithoutItsPadding() =>
        Assert.True((await Validate(Command(Percent("  " + new string('x', BillingScheduleItem.NameMaxLength) + "  ", 50m, Day(1))))).IsValid);

    [Fact]
    public async Task Create_AnItemWithoutAShare_ReportsThePercentageAndTheAmount()
    {
        var item = new BillingPlanItemInput(Set<string?>("A"), default, default, Set<DateOnly?>(Day(1)), default);

        var result = await Validate(Command(item));

        Assert.Equal(["items.0.amount", "items.0.percentage"], Fields(result));
        Assert.Contains(result.Errors, e => e.ErrorMessage.Equals("The items.0.percentage field is required when items.0.amount is not present.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => e.ErrorMessage.Equals("The items.0.amount field is required when items.0.percentage is not present.", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(0, "must be greater than 0")]
    [InlineData(-1, "must be greater than 0")]
    [InlineData(101, "must not be greater than 100")]
    public async Task Create_APercentageOutOfRange_ReportsIt(int percentage, string expected)
    {
        var result = await Validate(Command(Percent("A", percentage, Day(1))));

        Assert.Equal(["items.0.percentage"], Fields(result));
        Assert.Equal($"The items.0.percentage field {expected}.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task Create_AnAmountWithTooManyDecimals_ReportsIt()
    {
        var result = await Validate(Command(Fixed("A", 10.005m, Day(1))));

        Assert.Equal(["items.0.amount"], Fields(result));
        Assert.Equal("The items.0.amount field must have no more than 2 decimal places.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task Create_ANonPositiveAmount_ReportsIt()
    {
        var result = await Validate(Command(Fixed("A", 0m, Day(1))));

        Assert.Equal(["items.0.amount"], Fields(result));
        Assert.Equal("The items.0.amount field must be greater than 0.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task Create_ANegativeAmountWithDecimals_ReportsBothProblems()
    {
        var result = await Validate(Command(Fixed("A", -0.001m, Day(1))));

        Assert.Equal(2, result.Errors.Count);
        Assert.Equal(["items.0.amount"], Fields(result));
    }

    [Fact]
    public async Task Create_AnItemWithoutATargetDate_ReportsIt()
    {
        var item = Percent("A", 50m, Day(1)) with { TargetDate = Set<DateOnly?>(null) };

        var result = await Validate(Command(item));

        Assert.Equal(["items.0.target_date"], Fields(result));
        Assert.Equal("The items.0.target date field is required.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task Create_ReportsTheProblemsOfEveryItemWithItsPosition()
    {
        var bad = new BillingPlanItemInput(default, default, default, default, default);

        var result = await Validate(Command(Percent("A", 10m, Day(1)), bad, bad));

        Assert.Equal(
            ["items.1.amount", "items.1.name", "items.1.percentage", "items.1.target_date", "items.2.amount", "items.2.name", "items.2.percentage", "items.2.target_date"],
            Fields(result));
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private static List<string> Fields(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private CreateBillingPlanCommand Command(params BillingPlanItemInput[] items) => new()
    {
        SalesOrderId = Set<Guid?>(_order.Id),
        Items = Set<IReadOnlyList<BillingPlanItemInput>?>(items),
    };

    private Task<ValidationResult> Validate(CreateBillingPlanCommand command) =>
        new CreateBillingPlanCommandValidator(_harness.Sales.Orders).ValidateAsync(command);
}
