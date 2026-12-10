// <copyright file="PricingValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Pricing.Items;
using FatturaFacile.Application.Pricing.MarginPolicies;
using FatturaFacile.Application.Pricing.SpecialPrices;
using FatturaFacile.Domain.Crm;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Pricing;

public sealed class PricingValidatorTests
{
    private static readonly Guid Product = Guid.NewGuid();
    private readonly Contact _customer = NewCustomer();
    private readonly Mock<IProductLookup> _products = new();
    private readonly InMemoryRepository<Contact> _contacts = new();

    public PricingValidatorTests()
    {
        _ = _products.Setup(p => p.ExistsAsync(Product, It.IsAny<CancellationToken>())).ReturnsAsync(true);
    }

    [Fact]
    public async Task Item_Create_RequiresTheProductAndThePrice()
    {
        var result = await ItemValidator().ValidateAsync(new SavePriceListItemCommand(Guid.NewGuid()));

        Assert.Equal(["price", "product_id"], Fields(result));
    }

    [Fact]
    public async Task Item_Update_ChecksOnlyTheFieldsItSends()
    {
        var empty = await ItemValidator().ValidateAsync(new SavePriceListItemCommand(Guid.NewGuid(), Guid.NewGuid()));
        var nulls = await ItemValidator().ValidateAsync(new SavePriceListItemCommand(Guid.NewGuid(), Guid.NewGuid()) { Fields = new PriceListItemFields { ProductId = Set<Guid?>(null), Price = Set<decimal?>(null) } });

        Assert.True(empty.IsValid);
        Assert.Equal(["price", "product_id"], Fields(nulls));
    }

    [Fact]
    public async Task Item_ChecksProductQuantitiesDiscountAndWindow()
    {
        var command = new SavePriceListItemCommand(Guid.NewGuid())
        {
            Fields = new PriceListItemFields
            {
                ProductId = Set<Guid?>(Guid.NewGuid()),
                Price = Set<decimal?>(-1m),
                MinQuantity = Set<decimal?>(5m),
                MaxQuantity = Set<decimal?>(2m),
                DiscountCascade = Set<string?>("a+b"),
                DiscountMode = Set<string?>("X"),
                ValidTo = Set<DateOnly?>(new DateOnly(2026, 1, 1)),
            },
            Reason = Set<string?>(new string('r', 256)),
        };

        var result = await ItemValidator().ValidateAsync(command);

        Assert.Equal(["discount_cascade", "discount_mode", "max_quantity", "price", "product_id", "reason", "valid_to"], Fields(result));
    }

    [Fact]
    public async Task Item_AcceptsAValidItem()
    {
        var command = new SavePriceListItemCommand(Guid.NewGuid())
        {
            Fields = new PriceListItemFields
            {
                ProductId = Set<Guid?>(Product),
                Price = Set<decimal?>(1m),
                MinQuantity = Set<decimal?>(1m),
                MaxQuantity = Set<decimal?>(1m),
                DiscountCascade = Set<string?>("10,5 + 5"),
                DiscountMode = Set<string?>("ADDITIVE"),
                ValidFrom = Set<DateOnly?>(new DateOnly(2026, 1, 1)),
                ValidTo = Set<DateOnly?>(new DateOnly(2026, 1, 1)),
            },
        };

        Assert.True((await ItemValidator().ValidateAsync(command)).IsValid);
    }

    [Fact]
    public async Task Bulk_ChecksTheListOfRowsAndEveryRow()
    {
        var validator = new BulkSavePriceListItemsCommandValidator(new PriceListItemRules(_products.Object));
        var tooMany = new BulkSavePriceListItemsCommand(Guid.NewGuid()) { Items = Set<IReadOnlyList<PriceListItemFields>?>([.. Enumerable.Repeat(Row(), 1001)]) };
        var rows = new BulkSavePriceListItemsCommand(Guid.NewGuid())
        {
            Items = Set<IReadOnlyList<PriceListItemFields>?>([new PriceListItemFields(), new PriceListItemFields { ProductId = Set<Guid?>(Product), Price = Set<decimal?>(1m), MinQuantity = Set<decimal?>(0m) }]),
            Reason = Set<string?>(new string('r', 256)),
        };

        var missing = await validator.ValidateAsync(new BulkSavePriceListItemsCommand(Guid.NewGuid()));
        var none = await validator.ValidateAsync(new BulkSavePriceListItemsCommand(Guid.NewGuid()) { Items = Set<IReadOnlyList<PriceListItemFields>?>([]) });
        var many = await validator.ValidateAsync(tooMany);
        var invalid = await validator.ValidateAsync(rows);
        var valid = await validator.ValidateAsync(new BulkSavePriceListItemsCommand(Guid.NewGuid()) { Items = Set<IReadOnlyList<PriceListItemFields>?>([Row()]) });

        Assert.Equal(["items"], Fields(missing));
        Assert.Equal(["items"], Fields(none));
        Assert.Equal(["items"], Fields(many));
        Assert.Equal(["items.0.price", "items.0.product_id", "items.1.min_quantity", "reason"], Fields(invalid));
        Assert.True(valid.IsValid);
    }

    [Fact]
    public async Task SpecialPrice_Create_RequiresTheCustomerTheProductTheCurrencyAndAPrice()
    {
        var result = await SpecialValidator().ValidateAsync(new SaveSpecialPriceCommand());

        Assert.Equal(["currency", "customer_id", "fixed_price", "product_id"], Fields(result));
    }

    [Fact]
    public async Task SpecialPrice_ChecksEveryField()
    {
        var command = new SaveSpecialPriceCommand
        {
            CustomerId = Set<Guid?>(Guid.NewGuid()),
            ProductId = Set<Guid?>(Guid.NewGuid()),
            Currency = Set<string?>("C"),
            FixedPrice = Set<decimal?>(-1m),
            DiscountCascade = Set<string?>("x"),
            DiscountMode = Set<string?>("Y"),
            ValidTo = Set<DateOnly?>(new DateOnly(2026, 1, 1)),
            Reason = Set<string?>(new string('r', 256)),
        };

        var result = await SpecialValidator().ValidateAsync(command);

        Assert.Equal(["currency", "customer_id", "discount_cascade", "discount_mode", "fixed_price", "product_id", "reason", "valid_to"], Fields(result));
    }

    [Fact]
    public async Task SpecialPrice_AcceptsAKnownCustomerAndAPriceOrACascade()
    {
        _contacts.Items.Add(_customer);
        var priced = new SaveSpecialPriceCommand { CustomerId = Set<Guid?>(_customer.Id), ProductId = Set<Guid?>(Product), Currency = Set<string?>("CHF"), FixedPrice = Set<decimal?>(1m) };
        var cascade = priced with { FixedPrice = Set<decimal?>(null), DiscountCascade = Set<string?>("5") };
        var update = new SaveSpecialPriceCommand(Guid.NewGuid()) { FixedPrice = Set<decimal?>(null) };

        Assert.True((await SpecialValidator().ValidateAsync(priced)).IsValid);
        Assert.True((await SpecialValidator().ValidateAsync(cascade)).IsValid);
        Assert.True((await SpecialValidator().ValidateAsync(update)).IsValid);
    }

    [Fact]
    public async Task MarginPolicy_Create_RequiresTheScopeTheMarginAndTheScopedRecord()
    {
        var result = await new SaveMarginPolicyCommandValidator().ValidateAsync(new SaveMarginPolicyCommand());

        Assert.Equal(["min_margin_percent", "scope", "scope_id"], Fields(result));
    }

    [Fact]
    public async Task MarginPolicy_ChecksEveryField()
    {
        var command = new SaveMarginPolicyCommand
        {
            Scope = Set<string?>("SHOP"),
            ScopeId = Set<Guid?>(Guid.NewGuid()),
            MinMarginPercent = Set<decimal?>(101m),
            CostBasis = Set<string?>("GUESS"),
            BlockOnViolation = Set<bool?>(null),
            RequiresApprovalRole = Set<string?>(new string('r', 41)),
        };

        var result = await new SaveMarginPolicyCommandValidator().ValidateAsync(command);

        Assert.Equal(["block_on_violation", "cost_basis", "min_margin_percent", "requires_approval_role", "scope"], Fields(result));
    }

    [Fact]
    public async Task MarginPolicy_AcceptsAGlobalPolicyWithoutAScopedRecord()
    {
        var global = new SaveMarginPolicyCommand { Scope = Set<string?>("GLOBAL"), MinMarginPercent = Set<decimal?>(-100m), BlockOnViolation = Set<bool?>(true) };
        var update = new SaveMarginPolicyCommand(Guid.NewGuid()) { Scope = Set<string?>("GLOBAL") };

        Assert.True((await new SaveMarginPolicyCommandValidator().ValidateAsync(global)).IsValid);
        Assert.True((await new SaveMarginPolicyCommandValidator().ValidateAsync(update)).IsValid);
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private static string[] Fields(FluentValidation.Results.ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private static PriceListItemFields Row() => new() { ProductId = Set<Guid?>(Product), Price = Set<decimal?>(1m) };

    private static Contact NewCustomer()
    {
        var contact = new Contact(ContactTypes.Customer, "CH");
        contact.SetLegalProfile(LegalTypes.Company, "Acme", null, null);
        return contact;
    }

    private SavePriceListItemCommandValidator ItemValidator() => new(new PriceListItemRules(_products.Object));

    private SaveSpecialPriceCommandValidator SpecialValidator() => new(_contacts, _products.Object);
}
