// <copyright file="PricingPromotionValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Pricing.MarginOverrides;
using FatturaFacile.Application.Pricing.Promotions;
using FatturaFacile.Application.Pricing.Resolution;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Pricing;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Pricing;

public sealed class PricingPromotionValidatorTests
{
    private readonly InMemoryRepository<Promotion> _promotions = new();
    private readonly InMemoryRepository<CatalogProduct> _products = new();
    private readonly InMemoryRepository<Contact> _contacts = new();
    private readonly CatalogProduct _product;

    public PricingPromotionValidatorTests()
    {
        _product = new CatalogProduct("SKU-1", "Product");
        _products.Items.Add(_product);
    }

    [Fact]
    public async Task Promotion_Create_RequiresTheCodeTheNameTheTypeAndTheRules()
    {
        var result = await PromotionValidator().ValidateAsync(new SavePromotionCommand());

        Assert.Equal(["code", "name", "rules", "type"], Fields(result));
    }

    [Fact]
    public async Task Promotion_Update_ChecksOnlyTheFieldsItSends()
    {
        var empty = await PromotionValidator().ValidateAsync(new SavePromotionCommand(Guid.NewGuid()));
        var nulls = await PromotionValidator().ValidateAsync(new SavePromotionCommand(Guid.NewGuid()) { Code = Set<string?>(null), Name = Set<string?>(null), Type = Set<string?>(null), Rules = Set<JsonElement?>(null) });

        Assert.True(empty.IsValid);
        Assert.Equal(["code", "name", "rules", "type"], Fields(nulls));
    }

    [Fact]
    public async Task Promotion_ChecksTheLengthsTheTypeTheWindowAndTheFlags()
    {
        var command = new SavePromotionCommand
        {
            Code = Set<string?>(new string('c', 41)),
            Name = Set<string?>(new string('n', 161)),
            Type = Set<string?>("NOPE"),
            Rules = Set<JsonElement?>(Json("{}")),
            ValidTo = Set<DateOnly?>(new DateOnly(2026, 1, 1)),
            IsStackable = Set<bool?>(null),
            IsActive = Set<bool?>(null),
        };

        var result = await PromotionValidator().ValidateAsync(command);

        Assert.Equal(["code", "is_active", "is_stackable", "name", "type", "valid_to"], Fields(result));
    }

    [Fact]
    public async Task Promotion_TheCodeMustBeUnique_ExceptForThePromotionItself()
    {
        var existing = new Promotion("SUMMER", "Summer", "FREE_GIFT", "{}");
        _promotions.Items.Add(existing);

        var clash = await PromotionValidator().ValidateAsync(Valid("SUMMER"));
        var ownCode = await PromotionValidator().ValidateAsync(new SavePromotionCommand(existing.Id) { Code = Set<string?>("SUMMER") });
        var free = await PromotionValidator().ValidateAsync(Valid("WINTER"));

        Assert.Equal(["code"], Fields(clash));
        Assert.Equal("The code has already been taken.", clash.Errors[0].ErrorMessage);
        Assert.True(ownCode.IsValid);
        Assert.True(free.IsValid);
    }

    [Fact]
    public async Task Promotion_TheProductsOfTheRulesMustExist()
    {
        var known = _product.Id;
        var rules = $$"""
            {"product_id":"{{known}}","trigger_product_id":"{{Guid.NewGuid()}}","gift_product_id":"nope","product_ids":["{{known}}","{{Guid.NewGuid()}}",5]}
            """;

        var result = await PromotionValidator().ValidateAsync(Valid("R", rules));

        Assert.Equal(["rules.gift_product_id", "rules.product_ids.1", "rules.product_ids.2", "rules.trigger_product_id"], Fields(result));
        Assert.Equal("The rules.gift product id field must be a valid UUID.", Messages(result, "rules.gift_product_id"));
        Assert.Equal("The selected rules.trigger product id is invalid.", Messages(result, "rules.trigger_product_id"));
        Assert.Equal("The rules.product ids.2 field must be a valid UUID.", Messages(result, "rules.product_ids.2"));
    }

    [Fact]
    public async Task Promotion_TheProductListMustBeAnArray()
    {
        var result = await PromotionValidator().ValidateAsync(Valid("R", /*lang=json,strict*/ """{"product_ids":"x"}"""));

        Assert.Equal(["rules.product_ids"], Fields(result));
    }

    [Fact]
    public async Task Promotion_TheNumbersOfTheRulesAreChecked()
    {
        const string rules = /*lang=json,strict*/ """{"vat_treatment":"MAYBE","buy_qty":1,"pay_qty":"abc","discount_percent":150}""";

        var result = await PromotionValidator().ValidateAsync(Valid("R", rules));

        Assert.Equal(["rules.buy_qty", "rules.discount_percent", "rules.pay_qty", "rules.vat_treatment"], Fields(result));
        Assert.Equal("The rules.buy qty field must be at least 2.", Messages(result, "rules.buy_qty"));
        Assert.Equal("The rules.discount percent field must not be greater than 100.", Messages(result, "rules.discount_percent"));
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ """{"buy_qty":3,"pay_qty":3}""", "The rules.pay qty field must be less than rules.buy qty.")]
    [InlineData(/*lang=json,strict*/ """{"pay_qty":1}""", "The rules.pay qty field must be less than rules.buy qty.")]
    [InlineData(/*lang=json,strict*/ """{"buy_qty":3,"pay_qty":0}""", "The rules.pay qty field must be at least 1.")]
    [InlineData(/*lang=json,strict*/ """{"buy_qty":2.5}""", "The rules.buy qty field must be an integer.")]
    [InlineData(/*lang=json,strict*/ """{"buy_qty":true}""", "The rules.buy qty field must be an integer.")]
    [InlineData(/*lang=json,strict*/ """{"discount_percent":"x"}""", "The rules.discount percent field must be a number.")]
    [InlineData(/*lang=json,strict*/ """{"discount_percent":-1}""", "The rules.discount percent field must be at least 0.")]
    public async Task Promotion_TheQuantitiesAndThePercentagesAreChecked(string rules, string message)
    {
        var result = await PromotionValidator().ValidateAsync(Valid("R", rules));

        Assert.Contains(message, result.Errors.Select(e => e.ErrorMessage));
    }

    [Fact]
    public async Task Promotion_TheTiersAreChecked()
    {
        var invalid = await PromotionValidator().ValidateAsync(Valid("R", /*lang=json,strict*/ """{"tiers":[{"min_amount":-1,"discount_percent":101},{"min_amount":"x"},5]}"""));
        var notAnArray = await PromotionValidator().ValidateAsync(Valid("R", /*lang=json,strict*/ """{"tiers":"x"}"""));

        Assert.Equal(["rules.tiers.0.discount_percent", "rules.tiers.0.min_amount", "rules.tiers.1.discount_percent", "rules.tiers.1.min_amount", "rules.tiers.2.discount_percent", "rules.tiers.2.min_amount"], Fields(invalid));
        Assert.Equal("The rules.tiers.1.discount percent field is required when rules.tiers is present.", Messages(invalid, "rules.tiers.1.discount_percent"));
        Assert.Equal(["rules.tiers"], Fields(notAnArray));
    }

    [Fact]
    public async Task Promotion_AcceptsValidRules_AndRulesThatAreNotAnObject()
    {
        var rules = $$"""
            {"product_id":"{{_product.Id}}","buy_qty":3,"pay_qty":2,"vat_treatment":"WITH_VAT_RECOURSE","discount_percent":"12.5","tiers":[{"min_amount":0,"discount_percent":5}],"anything":"else"}
            """;

        var valid = await PromotionValidator().ValidateAsync(Valid("R", rules));
        var list = await PromotionValidator().ValidateAsync(Valid("R2", "[1,2]"));

        Assert.True(valid.IsValid);
        Assert.True(list.IsValid);
    }

    [Fact]
    public async Task Resolve_RequiresTheCurrencyAndTheLines()
    {
        var result = await ResolveValidator().ValidateAsync(new ResolvePricingQuery());

        Assert.Equal(["currency", "lines"], Fields(result));
    }

    [Fact]
    public async Task Resolve_ChecksTheHeaderAndEveryLine()
    {
        var customer = new Contact(ContactTypes.Customer, "CH");
        var query = new ResolvePricingQuery
        {
            CustomerId = Set<Guid?>(Guid.NewGuid()),
            Currency = Set<string?>("EURO"),
            Channel = Set<string?>("SHOP"),
            Lines = Set<IReadOnlyList<ResolveLineInput>?>([
                new ResolveLineInput(),
                new ResolveLineInput { ProductId = Set<Guid?>(Guid.NewGuid()), Quantity = Set<decimal?>(0m), ManualDiscountCascade = Set<string?>("a+b") },
                new ResolveLineInput { ProductId = Set<Guid?>(_product.Id), Quantity = Set<decimal?>(100_000_000m), ManualDiscountCascade = Set<string?>(new string('1', 121)) },
            ]),
        };
        _contacts.Items.Add(customer);

        var result = await ResolveValidator().ValidateAsync(query);

        Assert.Equal(["channel", "currency", "customer_id", "lines.0.product_id", "lines.0.quantity", "lines.1.manual_discount_cascade", "lines.1.product_id", "lines.1.quantity", "lines.2.manual_discount_cascade", "lines.2.quantity"], Fields(result));
    }

    [Fact]
    public async Task Resolve_ChecksTheNumberOfLines()
    {
        var none = await ResolveValidator().ValidateAsync(new ResolvePricingQuery { Currency = Set<string?>("EUR"), Lines = Set<IReadOnlyList<ResolveLineInput>?>([]) });
        var many = await ResolveValidator().ValidateAsync(new ResolvePricingQuery { Currency = Set<string?>("EUR"), Lines = Set<IReadOnlyList<ResolveLineInput>?>([.. Enumerable.Repeat(Line(), 201)]) });

        Assert.Equal(["lines"], Fields(none));
        Assert.Equal(["lines"], Fields(many));
    }

    [Fact]
    public async Task Resolve_AcceptsAValidRequest()
    {
        var customer = new Contact(ContactTypes.Customer, "CH");
        _contacts.Items.Add(customer);
        var query = new ResolvePricingQuery
        {
            CustomerId = Set<Guid?>(customer.Id),
            Currency = Set<string?>("chf"),
            Channel = Set<string?>("B2B"),
            Date = Set<DateOnly?>(new DateOnly(2026, 6, 15)),
            Lines = Set<IReadOnlyList<ResolveLineInput>?>([Line()]),
        };

        var result = await ResolveValidator().ValidateAsync(query);
        var anonymous = await ResolveValidator().ValidateAsync(new ResolvePricingQuery { CustomerId = Set<Guid?>(null), Currency = Set<string?>("EUR"), Lines = Set<IReadOnlyList<ResolveLineInput>?>([Line()]) });

        Assert.True(result.IsValid);
        Assert.True(anonymous.IsValid);
    }

    [Fact]
    public async Task Approve_RequiresTheTypeAndTheDocument()
    {
        var validator = new ApproveMarginOverrideCommandValidator();

        var empty = await validator.ValidateAsync(new ApproveMarginOverrideCommand());
        var invalid = await validator.ValidateAsync(new ApproveMarginOverrideCommand { DocumentType = Set<string?>("invoice"), DocumentId = Set<Guid?>(Guid.NewGuid()), Notes = Set<string?>(new string('n', 2001)) });
        var valid = await validator.ValidateAsync(new ApproveMarginOverrideCommand { DocumentType = Set<string?>("sales_order"), DocumentId = Set<Guid?>(Guid.NewGuid()), Notes = Set<string?>("ok") });

        Assert.Equal(["document_id", "document_type"], Fields(empty));
        Assert.Equal(["document_type", "notes"], Fields(invalid));
        Assert.True(valid.IsValid);
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private static JsonElement Json(string text)
    {
        using var document = JsonDocument.Parse(text);
        return document.RootElement.Clone();
    }

    private static string[] Fields(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private static string Messages(ValidationResult result, string field) =>
        string.Join(' ', result.Errors.Where(e => string.Equals(e.PropertyName, field, StringComparison.Ordinal)).Select(e => e.ErrorMessage));

    private static SavePromotionCommand Valid(string code, string rules = "{}") => new()
    {
        Code = Set<string?>(code),
        Name = Set<string?>("Name"),
        Type = Set<string?>("BUY_X_GET_Y"),
        Rules = Set<JsonElement?>(Json(rules)),
    };

    private ResolveLineInput Line() => new() { ProductId = Set<Guid?>(_product.Id), Quantity = Set<decimal?>(1m) };

    private SavePromotionCommandValidator PromotionValidator() => new(_promotions, new PromotionRulesChecker(_products));

    private ResolvePricingQueryValidator ResolveValidator() => new(_contacts, _products);
}
