// <copyright file="PricingEngineHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Pricing.Margin;
using FatturaFacile.Application.Pricing.Resolution;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Pricing;
using FatturaFacile.Domain.Quoting;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The in-memory repositories and the services of the price resolution and the margin guardrail, with builders for their data.
/// </summary>
public sealed class PricingEngineHarness
{
    public static readonly Guid Tenant = Guid.NewGuid();

    public static readonly DateOnly Day = new(2026, 6, 15);

    public InMemoryRepository<PriceList> Lists { get; } = new();

    public InMemoryRepository<PriceListItem> Items { get; } = new();

    public InMemoryRepository<CustomerSpecialPrice> Specials { get; } = new();

    public InMemoryRepository<CatalogProduct> Products { get; } = new();

    public InMemoryRepository<Promotion> Promotions { get; } = new();

    public InMemoryRepository<MarginPolicy> Policies { get; } = new();

    public InMemoryRepository<StockItem> Stock { get; } = new();

    public InMemoryRepository<MarginOverrideApproval> Approvals { get; } = new();

    public InMemoryRepository<Quote> Quotes { get; } = new();

    public InMemoryRepository<QuoteItem> QuoteItems { get; } = new();

    public InMemoryRepository<SalesOrder> Orders { get; } = new();

    public InMemoryRepository<SalesOrderItem> OrderItems { get; } = new();

    public InMemoryRepository<CpqQuote> CpqQuotes { get; } = new();

    public InMemoryRepository<CpqQuoteLine> CpqQuoteLines { get; } = new();

    public InMemoryRepository<TenantMembership> Memberships { get; } = new();

    public MarginGuardrail Guardrail => new(Policies, Stock, Approvals, Products);

    public PromotionEvaluator Evaluator => new(Promotions, Products);

    public PriceResolutionEngine Engine => new(Lists, Items, Specials, Products, Evaluator, Guardrail);

    public MarginDocumentLoader Documents => new(Quotes, QuoteItems, Orders, OrderItems, CpqQuotes, CpqQuoteLines);

    public static MarginDocument Document(CatalogProduct product, decimal unitPrice, decimal discount = 0m, decimal cost = 0m, Guid? priceList = null) =>
        new(Guid.NewGuid(), priceList, [new MarginDocumentLine(product.Id, unitPrice, discount, cost)]);

    public static PricingRequest Request(Guid product, decimal quantity, string? manual = null, string currency = "EUR", string channel = "DEFAULT", Guid? customer = null) =>
        new(customer, CustomerPriceListId: null, currency, channel, Day, [new PricingLine(product, quantity, manual)], DocumentPriceListId: null);

    public CatalogProduct AddProduct(decimal cost, decimal sale, decimal tax = 22m, Guid? category = null, string? sku = null)
    {
        var product = new CatalogProduct(sku ?? ("SKU-" + Guid.NewGuid().ToString("N")[..8]), "Product");
        product.AssignTenant(Tenant);
        product.SetPricing(cost, sale, tax);
        product.Classify(category, null, null);
        Products.Items.Add(product);
        return product;
    }

    public PriceList AddList(string currency = "EUR", bool isDefault = false, string? channel = null, string? rounding = null, int priority = 0)
    {
        var list = new PriceList("List " + Guid.NewGuid().ToString("N")[..6], currency);
        list.AssignTenant(Tenant);
        list.SetDefault(isDefault);
        list.SetChannel(channel);
        list.SetRoundingMode(rounding);
        list.SetPriority(priority);
        Lists.Items.Add(list);
        return list;
    }

    public PriceListItem AddItem(PriceList list, Guid product, decimal price, decimal min = 1m, decimal? max = null, string? cascade = null, string? mode = null)
    {
        var item = new PriceListItem(list.Id, Tenant, product, price);
        item.SetQuantityRange(min, max);
        item.SetDiscount(cascade, mode);
        Items.Items.Add(item);
        return item;
    }

    public CustomerSpecialPrice AddSpecial(Guid customer, Guid product, decimal? fixedPrice, string? cascade = null, string currency = "EUR", DateOnly? from = null, DateOnly? to = null)
    {
        var special = new CustomerSpecialPrice(customer, product, currency);
        special.AssignTenant(Tenant);
        special.SetFixedPrice(fixedPrice);
        special.SetDiscount(cascade, null);
        special.SetValidity(from, to);
        Specials.Items.Add(special);
        return special;
    }

    public MarginPolicy AddPolicy(string scope, Guid? scopeId, decimal min, bool block = true, string? role = null, string? basis = null)
    {
        var policy = new MarginPolicy(scope, min);
        policy.SetScope(scope, scopeId);
        policy.SetEnforcement(basis, block, role);
        policy.AssignTenant(Tenant);
        Policies.Items.Add(policy);
        return policy;
    }

    public Promotion AddPromotion(string code, string type, string rules, bool stackable = false, bool active = true, DateOnly? from = null, DateOnly? to = null)
    {
        var promotion = new Promotion(code, "Promotion " + code, type, rules);
        promotion.AssignTenant(Tenant);
        promotion.SetFlags(stackable, active);
        promotion.SetValidity(from, to);
        Promotions.Items.Add(promotion);
        return promotion;
    }

    public (Quote Quote, QuoteItem Line) AddQuote(Guid product, decimal quantity, decimal unitPrice, decimal discount = 0m, decimal cost = 0m, Guid? priceList = null)
    {
        var quote = new Quote(Guid.NewGuid(), "QT-" + Guid.NewGuid().ToString("N")[..6], Day, "EUR");
        quote.AssignTenant(Tenant);
        quote.SetCommercialTerms(priceList, null, null, null);
        var line = new QuoteItem(quote.Id, "Line", quantity, unitPrice, 22m);
        line.AssignTenant(Tenant);
        line.SetProduct(product);
        line.SetAmounts(discount, quantity * unitPrice);
        line.SetCosts(cost, 0m);
        Quotes.Items.Add(quote);
        QuoteItems.Items.Add(line);
        return (quote, line);
    }

    public (SalesOrder Order, SalesOrderItem Line) AddOrder(Guid product, decimal quantity, decimal unitPrice, decimal discount = 0m, decimal cost = 0m)
    {
        var order = new SalesOrder(Guid.NewGuid(), "SO-" + Guid.NewGuid().ToString("N")[..6], Day, "EUR");
        order.AssignTenant(Tenant);
        var line = new SalesOrderItem(order.Id, "Line", quantity, unitPrice, 22m);
        line.AssignTenant(Tenant);
        line.SetProduct(product);
        line.SetAmounts(discount, quantity * unitPrice);
        line.SetCostPrice(cost);
        Orders.Items.Add(order);
        OrderItems.Items.Add(line);
        return (order, line);
    }
}
