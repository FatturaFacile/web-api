// <copyright file="DetermineSalesPriceQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Pricing;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Sales.Pricing;

public sealed class DetermineSalesPriceQueryValidatorTests
{
    private readonly Mock<IProductLookup> _products = new();
    private readonly Mock<IContactPricingLookup> _contacts = new();
    private readonly InMemoryRepository<PriceList> _priceLists = new();
    private readonly InMemoryRepository<DiscountPolicy> _policies = new();

    public DetermineSalesPriceQueryValidatorTests()
    {
        _products.Setup(p => p.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _contacts.Setup(c => c.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
    }

    [Fact]
    public void Constructor_RequiresItsDependencies()
    {
        Assert.Throws<ArgumentNullException>(() => new DetermineSalesPriceQueryValidator(null!, _contacts.Object, _priceLists, _policies));
        Assert.Throws<ArgumentNullException>(() => new DetermineSalesPriceQueryValidator(_products.Object, null!, _priceLists, _policies));
        Assert.Throws<ArgumentNullException>(() => new DetermineSalesPriceQueryValidator(_products.Object, _contacts.Object, null!, _policies));
        Assert.Throws<ArgumentNullException>(() => new DetermineSalesPriceQueryValidator(_products.Object, _contacts.Object, _priceLists, null!));
    }

    [Fact]
    public async Task OnlyTheProduct_IsValid() =>
        Assert.True((await Validate(WithProduct())).IsValid);

    [Fact]
    public async Task WithoutAProduct_IsRefused() =>
        Assert.Equal(["product_id"], Fields(await Validate(new DetermineSalesPriceQuery())));

    [Fact]
    public async Task AnUnknownProduct_IsRefused()
    {
        _products.Setup(p => p.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);

        Assert.Equal(["product_id"], Fields(await Validate(WithProduct())));
    }

    [Fact]
    public async Task AnUnknownContact_IsRefused()
    {
        _contacts.Setup(c => c.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);

        Assert.Equal(["contact_id"], Fields(await Validate(WithProduct() with { ContactId = new Optional<Guid?>(Guid.NewGuid()) })));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task AQuantityBelowOne_IsRefused(int quantity) =>
        Assert.Equal(["quantity"], Fields(await Validate(WithProduct() with { Quantity = new Optional<decimal?>(quantity) })));

    [Fact]
    public async Task TheListAndThePolicyMustExist()
    {
        var list = new PriceList("L", "EUR");
        _priceLists.Items.Add(list);
        var policy = new DiscountPolicy("P", "P");
        _policies.Items.Add(policy);

        Assert.True((await Validate(WithProduct() with { PriceListId = new Optional<Guid?>(list.Id), DiscountPolicyId = new Optional<Guid?>(policy.Id) })).IsValid);
        Assert.Equal(
            ["discount_policy_id", "price_list_id"],
            Fields(await Validate(WithProduct() with { PriceListId = new Optional<Guid?>(Guid.NewGuid()), DiscountPolicyId = new Optional<Guid?>(Guid.NewGuid()) })));
    }

    [Fact]
    public async Task ANegativeOrderAmount_IsRefused() =>
        Assert.Equal(["order_amount"], Fields(await Validate(WithProduct() with { OrderAmount = new Optional<decimal?>(-1m) })));

    private static DetermineSalesPriceQuery WithProduct() => new() { ProductId = new Optional<Guid?>(Guid.NewGuid()) };

    private static List<string> Fields(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private Task<ValidationResult> Validate(DetermineSalesPriceQuery query) =>
        new DetermineSalesPriceQueryValidator(_products.Object, _contacts.Object, _priceLists, _policies).ValidateAsync(query);
}
