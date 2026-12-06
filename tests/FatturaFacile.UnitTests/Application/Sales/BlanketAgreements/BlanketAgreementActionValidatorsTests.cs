// <copyright file="BlanketAgreementActionValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.BlanketAgreements;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Sales.BlanketAgreements;

public sealed class BlanketAgreementActionValidatorsTests
{
    private readonly InMemoryRepository<BlanketAgreementLine> _lines = new();
    private readonly InMemoryRepository<Warehouse> _warehouses = new();
    private readonly BlanketAgreementLine _line = new(Guid.NewGuid(), 1, "Widget", 10m, 5m, 22m);
    private readonly Warehouse _warehouse = new("MAIN", "Main");

    public BlanketAgreementActionValidatorsTests()
    {
        _lines.Items.Add(_line);
        _warehouses.Items.Add(_warehouse);
    }

    [Fact]
    public async Task CallOff_ByQuantityOrByAmount_IsValid()
    {
        Assert.True((await CallOff(Release(_line.Id, 1m, null))).IsValid);
        Assert.True((await CallOff(Release(_line.Id, null, 10m))).IsValid);
        Assert.True((await CallOff(Release(_line.Id, 1m, 10m))).IsValid);
    }

    [Fact]
    public async Task CallOff_WithoutLines_ReportsThem()
    {
        var result = await Validate(new CallOffBlanketAgreementCommand(Guid.NewGuid()));

        Assert.Equal(["lines"], Fields(result));
        Assert.Equal("The lines field is required.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task CallOff_WithNullLines_ReportsThem()
    {
        var command = new CallOffBlanketAgreementCommand(Guid.NewGuid()) { Lines = Set<IReadOnlyList<CallOffLineInput>?>(null) };

        Assert.Equal(["lines"], Fields(await Validate(command)));
    }

    [Fact]
    public async Task CallOff_WithAnEmptyListOfLines_ReportsThem()
    {
        var result = await Validate(new CallOffBlanketAgreementCommand(Guid.NewGuid()) { Lines = Set<IReadOnlyList<CallOffLineInput>?>([]) });

        Assert.Equal(["lines"], Fields(result));
        Assert.Equal("The lines field must have at least 1 items.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task CallOff_ALineWithoutIdentifier_IsRefused()
    {
        var result = await CallOff(new CallOffLineInput(null, 1m, null));

        Assert.Equal(["lines.0.blanket_agreement_line_id"], Fields(result));
        Assert.Equal("The lines.0.blanket agreement line id field is required.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task CallOff_AnUnknownLine_IsRefused()
    {
        var result = await CallOff(Release(_line.Id, 1m, null), Release(Guid.NewGuid(), 1m, null));

        Assert.Equal(["lines.1.blanket_agreement_line_id"], Fields(result));
        Assert.Equal("The selected lines.1.blanket agreement line id is invalid.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task CallOff_WithoutQuantityNorAmount_ReportsBoth()
    {
        var result = await CallOff(Release(_line.Id, null, null));

        Assert.Equal(["lines.0.amount", "lines.0.quantity"], Fields(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The lines.0.quantity field is required when lines.0.amount is not present.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The lines.0.amount field is required when lines.0.quantity is not present.", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task CallOff_ANonPositiveQuantityOrAmount_IsRefused(int value)
    {
        var quantity = await CallOff(Release(_line.Id, value, null));
        var amount = await CallOff(Release(_line.Id, null, value));

        Assert.Equal(["lines.0.quantity"], Fields(quantity));
        Assert.Equal("The lines.0.quantity field must be greater than 0.", Assert.Single(quantity.Errors).ErrorMessage);
        Assert.Equal(["lines.0.amount"], Fields(amount));
        Assert.Equal("The lines.0.amount field must be greater than 0.", Assert.Single(amount.Errors).ErrorMessage);
    }

    [Fact]
    public async Task CallOff_AnUnknownWarehouse_IsRefused()
    {
        var command = ValidCallOff() with { WarehouseId = Set<Guid?>(Guid.NewGuid()) };

        var result = await Validate(command);

        Assert.Equal(["warehouse_id"], Fields(result));
        Assert.Equal("The selected warehouse id is invalid.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task CallOff_AKnownOrAbsentWarehouse_IsAccepted()
    {
        Assert.True((await Validate(ValidCallOff() with { WarehouseId = Set<Guid?>(_warehouse.Id) })).IsValid);
        Assert.True((await Validate(ValidCallOff() with { WarehouseId = Set<Guid?>(null) })).IsValid);
    }

    [Fact]
    public async Task Renew_WithoutDatesOrWithAValidPeriod_IsValid()
    {
        var validator = new RenewBlanketAgreementCommandValidator();

        Assert.True((await validator.ValidateAsync(new RenewBlanketAgreementCommand(Guid.NewGuid()))).IsValid);
        Assert.True((await validator.ValidateAsync(new RenewBlanketAgreementCommand(Guid.NewGuid()) { ValidFrom = Set<DateOnly?>(new DateOnly(2027, 1, 1)) })).IsValid);
        Assert.True((await validator.ValidateAsync(new RenewBlanketAgreementCommand(Guid.NewGuid()) { ValidTo = Set<DateOnly?>(new DateOnly(2027, 1, 1)) })).IsValid);
        Assert.True((await validator.ValidateAsync(new RenewBlanketAgreementCommand(Guid.NewGuid()) { ValidFrom = Set<DateOnly?>(new DateOnly(2027, 1, 1)), ValidTo = Set<DateOnly?>(new DateOnly(2027, 1, 1)) })).IsValid);
        Assert.True((await validator.ValidateAsync(new RenewBlanketAgreementCommand(Guid.NewGuid()) { ValidFrom = Set<DateOnly?>(new DateOnly(2027, 1, 1)), ValidTo = Set<DateOnly?>(null) })).IsValid);
    }

    [Fact]
    public async Task Renew_AnEndBeforeTheStart_IsRefused()
    {
        var command = new RenewBlanketAgreementCommand(Guid.NewGuid())
        {
            ValidFrom = Set<DateOnly?>(new DateOnly(2027, 1, 2)),
            ValidTo = Set<DateOnly?>(new DateOnly(2027, 1, 1)),
        };

        var result = await new RenewBlanketAgreementCommandValidator().ValidateAsync(command);

        Assert.Equal(["valid_to"], Fields(result));
        Assert.Equal("The valid to field must be a date after or equal to valid from.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("30")]
    [InlineData("0")]
    [InlineData("-5")]
    public async Task List_AnEmptyOrIntegerExpiryWindow_IsValid(string? days) =>
        Assert.True((await new ListBlanketAgreementsQueryValidator().ValidateAsync(new ListBlanketAgreementsQuery(GridRequest.Default, ExpiringWithinDays: days))).IsValid);

    [Theory]
    [InlineData("abc")]
    [InlineData("1.5")]
    [InlineData("10 days")]
    public async Task List_ANonIntegerExpiryWindow_IsRefused(string days)
    {
        var result = await new ListBlanketAgreementsQueryValidator().ValidateAsync(new ListBlanketAgreementsQuery(GridRequest.Default, ExpiringWithinDays: days));

        Assert.Equal(["expiring_within_days"], Fields(result));
        Assert.Equal("The expiring within days field must be an integer.", Assert.Single(result.Errors).ErrorMessage);
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private static List<string> Fields(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private static CallOffLineInput Release(Guid line, decimal? quantity, decimal? amount) => new(line, quantity, amount);

    private CallOffBlanketAgreementCommand ValidCallOff() =>
        new(Guid.NewGuid()) { Lines = Set<IReadOnlyList<CallOffLineInput>?>([Release(_line.Id, 1m, null)]) };

    private Task<ValidationResult> CallOff(params CallOffLineInput[] lines) =>
        Validate(new CallOffBlanketAgreementCommand(Guid.NewGuid()) { Lines = Set<IReadOnlyList<CallOffLineInput>?>(lines) });

    private Task<ValidationResult> Validate(CallOffBlanketAgreementCommand command) =>
        new CallOffBlanketAgreementCommandValidator(_lines, _warehouses).ValidateAsync(command);
}
