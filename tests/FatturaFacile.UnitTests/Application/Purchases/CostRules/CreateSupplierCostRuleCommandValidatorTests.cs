// <copyright file="CreateSupplierCostRuleCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Purchases.CostRules;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Purchases.CostRules;

public sealed class CreateSupplierCostRuleCommandValidatorTests
{
    private readonly PurchasesHarness _purchases = new();

    [Fact]
    public async Task Validate_AValidRule_IsValid()
    {
        var supplier = _purchases.AddSupplier("Acme");

        var result = await Validate(new CreateSupplierCostRuleCommand(supplier.Id, "fuel", Guid.NewGuid()));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_AGenericRuleWithoutKeyword_IsValid()
    {
        var supplier = _purchases.AddSupplier("Acme");

        Assert.True((await Validate(new CreateSupplierCostRuleCommand(supplier.Id, Keyword: null, Guid.NewGuid()))).IsValid);
        Assert.True((await Validate(new CreateSupplierCostRuleCommand(supplier.Id, "  ", Guid.NewGuid()))).IsValid);
    }

    [Fact]
    public async Task Validate_WithoutSupplierOrAccount_ReportsTheRequiredFields()
    {
        var result = await Validate(new CreateSupplierCostRuleCommand(SupplierId: null, Keyword: null, CostAccountId: null));

        Assert.Equal(["cost_account_id", "supplier_id"], Fields(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The supplier id field is required.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The cost account id field is required.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Validate_AnUnknownSupplier_IsRefused()
    {
        var result = await Validate(new CreateSupplierCostRuleCommand(Guid.NewGuid(), "fuel", Guid.NewGuid()));

        Assert.Equal(["supplier_id"], Fields(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The selected supplier id is invalid.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Validate_AnUnknownAccount_IsRefused()
    {
        var supplier = _purchases.AddSupplier("Acme");
        _purchases.Accounts.Setup(a => a.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var result = await Validate(new CreateSupplierCostRuleCommand(supplier.Id, "fuel", Guid.NewGuid()));

        Assert.Equal(["cost_account_id"], Fields(result));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(101)]
    public async Task Validate_AKeywordOutsideTheLengthRange_IsRefused(int length)
    {
        var keyword = new string('k', length);
        var supplier = _purchases.AddSupplier("Acme");

        var result = await Validate(new CreateSupplierCostRuleCommand(supplier.Id, keyword, Guid.NewGuid()));

        Assert.Equal(["Keyword"], Fields(result));
    }

    private static string[] Fields(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private Task<ValidationResult> Validate(CreateSupplierCostRuleCommand command) =>
        new CreateSupplierCostRuleCommandValidator(_purchases.Contacts, _purchases.Accounts.Object).ValidateAsync(command);
}
