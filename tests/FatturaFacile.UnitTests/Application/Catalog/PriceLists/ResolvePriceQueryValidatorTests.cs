// <copyright file="ResolvePriceQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.UnitTests.Application.Catalog.PriceLists;

public sealed class ResolvePriceQueryValidatorTests
{
    private readonly Guid _product = Guid.NewGuid();
    private readonly Guid _contact = Guid.NewGuid();
    private readonly Mock<IProductLookup> _products = new();
    private readonly Mock<IContactPricingLookup> _contacts = new();

    public ResolvePriceQueryValidatorTests()
    {
        _products.Setup(p => p.ExistsAsync(_product, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _contacts.Setup(c => c.ExistsAsync(_contact, It.IsAny<CancellationToken>())).ReturnsAsync(true);
    }

    [Fact]
    public void Constructor_NullDependencies_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => new ResolvePriceQueryValidator(null!, _contacts.Object));
        Assert.Throws<ArgumentNullException>(() => new ResolvePriceQueryValidator(_products.Object, null!));
    }

    [Fact]
    public async Task ProductOnly_Passes() =>
        Assert.True((await Validate(Valid())).IsValid);

    [Fact]
    public async Task Everything_Passes() =>
        Assert.True((await Validate(Valid() with { ContactId = new Optional<Guid?>(_contact), Quantity = new Optional<decimal?>(2m) })).IsValid);

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ProductId_IsRequired(bool supplied)
    {
        var query = new ResolvePriceQuery { ProductId = supplied ? new Optional<Guid?>(null) : default };

        Assert.Equal(["product_id"], ErrorFields(await Validate(query)));
    }

    [Fact]
    public async Task ProductId_MustExist() =>
        Assert.Equal(["product_id"], ErrorFields(await Validate(new ResolvePriceQuery { ProductId = new Optional<Guid?>(Guid.NewGuid()) })));

    [Fact]
    public async Task ContactId_MustExistWhenSupplied()
    {
        Assert.Equal(["contact_id"], ErrorFields(await Validate(Valid() with { ContactId = new Optional<Guid?>(Guid.NewGuid()) })));
        Assert.True((await Validate(Valid() with { ContactId = new Optional<Guid?>(null) })).IsValid);
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(-1, false)]
    [InlineData(0.001, true)]
    public async Task Quantity_MustBeGreaterThanZero(double quantity, bool valid)
    {
        var result = await Validate(Valid() with { Quantity = new Optional<decimal?>(Math.Round((decimal)quantity, 8, MidpointRounding.ToEven)) });

        Assert.Equal(valid, result.IsValid);
    }

    [Fact]
    public async Task Quantity_NullIsAccepted() =>
        Assert.True((await Validate(Valid() with { Quantity = new Optional<decimal?>(null) })).IsValid);

    private static string[] ErrorFields(FluentValidation.Results.ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private ResolvePriceQuery Valid() => new() { ProductId = new Optional<Guid?>(_product) };

    private Task<FluentValidation.Results.ValidationResult> Validate(ResolvePriceQuery query) =>
        new ResolvePriceQueryValidator(_products.Object, _contacts.Object).ValidateAsync(query);
}
