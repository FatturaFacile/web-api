// <copyright file="CreateIntragroupDividendCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CreateIntragroupDividendCommandValidatorTests
{
    private readonly ConsolidationHarness _harness = new();
    private readonly ConsolidationGroup _group;

    public CreateIntragroupDividendCommandValidatorTests()
    {
        _group = _harness.AddGroup();
        _ = _harness.AddMember(_group, _harness.Parent);
        _ = _harness.AddMember(_group, _harness.Subsidiary);
    }

    [Fact]
    public async Task Validate_AcceptsACompleteCommand() =>
        Assert.Empty(Properties(await Validator().ValidateAsync(Valid())));

    [Fact]
    public async Task Validate_LeavesAnUnknownGroupToTheHandler() =>
        Assert.Empty(Properties(await Validator().ValidateAsync(Valid() with { GroupId = Guid.NewGuid(), PayerTenantId = _harness.Outsider.Id })));

    [Fact]
    public async Task Validate_RequiresEveryField()
    {
        var result = await Validator().ValidateAsync(new CreateIntragroupDividendCommand(_group.Id));

        Assert.Equal(["amount", "dividend_date", "equity_account_id", "income_account_id", "payer_tenant_id", "receiver_tenant_id"], Properties(result));
    }

    [Fact]
    public async Task Validate_PayerAndReceiverMustDiffer()
    {
        var result = await Validator().ValidateAsync(Valid() with { ReceiverTenantId = _harness.Parent.Id });

        Assert.Equal(["receiver_tenant_id"], Properties(result));
    }

    [Fact]
    public async Task Validate_PayerAndReceiverMustBeMembers()
    {
        var result = await Validator().ValidateAsync(Valid() with { PayerTenantId = _harness.Outsider.Id, ReceiverTenantId = Guid.NewGuid() });

        Assert.Equal(["payer_tenant_id", "receiver_tenant_id"], Properties(result));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Validate_TheAmountIsAboveZero(int amount)
    {
        var result = await Validator().ValidateAsync(Valid() with { Amount = amount });

        Assert.Equal(["amount"], Properties(result));
    }

    [Fact]
    public async Task Validate_TheAmountHasAtMostFourDecimals()
    {
        Assert.Empty(Properties(await Validator().ValidateAsync(Valid() with { Amount = 1.2345m })));
        Assert.Equal(["amount"], Properties(await Validator().ValidateAsync(Valid() with { Amount = 1.23456m })));
    }

    private static List<string> Properties(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private CreateIntragroupDividendCommandValidator Validator() => new(_harness.MemberCheck);

    private CreateIntragroupDividendCommand Valid() => new(_group.Id)
    {
        PayerTenantId = _harness.Parent.Id,
        ReceiverTenantId = _harness.Subsidiary.Id,
        DividendDate = new DateOnly(2026, 3, 31),
        Amount = 10m,
        IncomeAccountId = Guid.NewGuid(),
        EquityAccountId = Guid.NewGuid(),
    };
}
