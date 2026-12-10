// <copyright file="VariantHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Application.Inventory.Variants;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// A parent product with the in-memory repositories and the services the variant handlers and validators need.
/// </summary>
public sealed class VariantHarness
{
    public VariantHarness()
    {
        Parent = new CatalogProduct("TSHIRT", "T-Shirt");
        Parent.SetSalePrice(20m);
        Parent.AssignTenant(Tenant);
        Products = new InMemoryRepository<CatalogProduct>(Parent);
        Movements = new InMemoryRepository<StockMovement>();
        _ = UnitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _ = Tenants.SetupGet(t => t.TenantId).Returns(Tenant);
        _ = Translator
            .Setup(t => t.TranslateAsync(It.IsAny<string>(), null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync((string?)null);
        Factory = new ProductVariantFactory(Products, Translator.Object);
        Stock = new ProductStockReader(Movements);
    }

    public Guid Tenant { get; } = Guid.NewGuid();

    public CatalogProduct Parent { get; }

    public InMemoryRepository<CatalogProduct> Products { get; }

    public InMemoryRepository<StockMovement> Movements { get; }

    public Mock<IUnitOfWork> UnitOfWork { get; } = new();

    public Mock<ITenantProvider> Tenants { get; } = new();

    public Mock<ITranslator> Translator { get; } = new();

    public ProductVariantFactory Factory { get; }

    public ProductStockReader Stock { get; }

    public static JsonElement Json(string text) => JsonElement.Parse(text);

    public static Optional<IReadOnlyDictionary<string, JsonElement>?> Attrs(string text) =>
        new(JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(text));

    public static Optional<T> Opt<T>(T value) => new(value);

    public CatalogProduct AddVariant(string sku, string size)
    {
        var variant = CatalogProduct.CreateVariant(
            Parent,
            sku,
            "T-Shirt (size: " + size + ")",
            20m,
            new Dictionary<string, string> { ["size"] = size },
            discontinueOnZeroStock: false);
        variant.AssignTenant(Tenant);
        Products.Items.Add(variant);
        return variant;
    }
}
