// <copyright file="ProductVariantFactoryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Variants;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class ProductVariantFactoryTests
{
    [Fact]
    public void Signature_IgnoresCaseOrderAndBlanks()
    {
        var first = ProductVariantFactory.Signature(new Dictionary<string, string> { ["Size"] = " M ", ["Color"] = "Red" });
        var second = ProductVariantFactory.Signature(new Dictionary<string, string> { ["color"] = "red", ["size"] = "m" });

        Assert.Equal(first, second);
        Assert.NotEqual(first, ProductVariantFactory.Signature(Attrs("size", "L")));
        Assert.Throws<ArgumentNullException>(() => ProductVariantFactory.Signature(null!));
    }

    [Fact]
    public void Combinations_BuildTheCartesianProductInOrder()
    {
        var matrix = new List<KeyValuePair<string, IReadOnlyList<string>>>
        {
            new("size", ["S", "M"]),
            new("color", ["red", "blue"]),
        };

        var combinations = ProductVariantFactory.Combinations(matrix);

        Assert.Equal(4, combinations.Count);
        Assert.Equal("S", combinations[0]["size"]);
        Assert.Equal("red", combinations[0]["color"]);
        Assert.Equal("blue", combinations[1]["color"]);
        Assert.Equal("M", combinations[2]["size"]);
        Assert.Throws<ArgumentNullException>(() => ProductVariantFactory.Combinations(null!));
    }

    [Fact]
    public void Combinations_RejectTooManyVariants()
    {
        var many = Enumerable.Range(0, 20).Select(i => i.ToString(System.Globalization.CultureInfo.InvariantCulture)).ToArray();
        var matrix = new List<KeyValuePair<string, IReadOnlyList<string>>> { new("a", many), new("b", many) };

        var failure = Assert.Throws<FieldRuleViolationException>(() => ProductVariantFactory.Combinations(matrix));

        Assert.Equal(ProductVariantFactory.TooManyCombinationsCode, failure.Code);
        Assert.Equal("attributes", failure.Field);
    }

    [Fact]
    public void NameFor_DescribesTheAttributesAndTruncates()
    {
        var parent = new CatalogProduct("P", "Shirt");
        var longParent = new CatalogProduct("L", new string('x', CatalogProduct.NameMaxLength));

        Assert.Equal("Shirt (size: M)", ProductVariantFactory.NameFor(parent, Attrs("size", "M")));
        Assert.Equal(CatalogProduct.NameMaxLength, ProductVariantFactory.NameFor(longParent, Attrs("size", "M")).Length);
        Assert.Throws<ArgumentNullException>(() => ProductVariantFactory.NameFor(null!, Attrs("a", "b")));
        Assert.Throws<ArgumentNullException>(() => ProductVariantFactory.NameFor(parent, null!));
    }

    [Fact]
    public void PriceFor_AppliesTheModifier()
    {
        var parent = new CatalogProduct("P", "Shirt");
        parent.SetSalePrice(20m);

        Assert.Equal(20m, ProductVariantFactory.PriceFor(parent, null));
        Assert.Equal(20m, ProductVariantFactory.PriceFor(parent, new PriceModifier(null, 5m)));
        Assert.Equal(25m, ProductVariantFactory.PriceFor(parent, new PriceModifier(PriceModifier.FixedType, 5m)));
        Assert.Equal(22m, ProductVariantFactory.PriceFor(parent, new PriceModifier(PriceModifier.PercentType, 10m)));
        Assert.Equal(20m, ProductVariantFactory.PriceFor(parent, new PriceModifier(PriceModifier.FixedType, null)));
        Assert.Equal(1.2346m, ProductVariantFactory.RoundPrice(1.23456m));
        Assert.Throws<ArgumentNullException>(() => ProductVariantFactory.PriceFor(null!, null));
    }

    [Fact]
    public void PriceFor_NegativeResult_IsRejected()
    {
        var parent = new CatalogProduct("P", "Shirt");
        parent.SetSalePrice(5m);

        var failure = Assert.Throws<FieldRuleViolationException>(() => ProductVariantFactory.PriceFor(parent, new PriceModifier(PriceModifier.FixedType, -10m)));

        Assert.Equal(ProductVariantFactory.PriceModifierInvalidCode, failure.Code);
    }

    [Fact]
    public async Task Lookups_DistinguishParentsFromVariants()
    {
        var parent = new CatalogProduct("P", "Shirt");
        var variant = CatalogProduct.CreateVariant(parent, "P-B", "Shirt B", 1m, Attrs("size", "B"), false);
        var other = CatalogProduct.CreateVariant(parent, "P-A", "Shirt A", 1m, Attrs("size", "A"), false);
        var factory = Factory(new InMemoryRepository<CatalogProduct>(parent, variant, other));

        Assert.Same(parent, await factory.GetParentAsync(parent.Id, CancellationToken.None));
        Assert.Same(variant, await factory.GetVariantAsync(variant.Id, CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => factory.GetParentAsync(variant.Id, CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => factory.GetVariantAsync(parent.Id, CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => factory.GetParentAsync(Guid.NewGuid(), CancellationToken.None));

        var variants = await factory.VariantsOfAsync(parent.Id, CancellationToken.None);
        Assert.Equal(["P-A", "P-B"], variants.Select(v => v.Sku));
        Assert.True(await factory.CombinationExistsAsync(parent.Id, Attrs("SIZE", "a"), null, CancellationToken.None));
        Assert.False(await factory.CombinationExistsAsync(parent.Id, Attrs("size", "a"), other.Id, CancellationToken.None));
        Assert.False(await factory.CombinationExistsAsync(parent.Id, Attrs("size", "C"), null, CancellationToken.None));
    }

    private static Dictionary<string, string> Attrs(string name, string value) => new(StringComparer.Ordinal) { [name] = value };

    private static ProductVariantFactory Factory(InMemoryRepository<CatalogProduct> products) =>
        new(products, new Mock<ITranslator>().Object);
}
