// <copyright file="ShopifyDriver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Domain.Ecommerce;

namespace FatturaFacile.Infrastructure.Ecommerce;

/// <summary>
/// Shopify Admin REST API. The access token travels in "X-Shopify-Access-Token" and the webhooks are signed with
/// HMAC-SHA256 (base 64) in "X-Shopify-Hmac-Sha256". Stock is set per inventory item at the location of the channel
/// settings. A product maps to a Shopify product, a variant to one of its variants.
/// </summary>
/// <param name="client">The guarded HTTP client.</param>
/// <param name="context">The channel with its revealed credentials.</param>
/// <param name="clock">The clock.</param>
internal sealed class ShopifyDriver(HttpClient client, EcommerceChannelContext context, TimeProvider clock) : EcommerceDriverBase(client, context, clock)
{
    private const string DefaultApiVersion = "2024-10";
    private const int OrdersPageSize = 250;

    private static readonly string[] SettledStatuses = ["paid", "partially_paid", "authorized", "partially_refunded"];

    /// <inheritdoc/>
    public override Task<bool> TestConnectionAsync(CancellationToken cancellationToken) =>
        ProbeAsync($"{ApiRoot()}/shop.json", query: null, cancellationToken);

    /// <inheritdoc/>
    public override async Task<IReadOnlyList<RemoteOrder>> PullOrdersAsync(DateTime? since, CancellationToken cancellationToken)
    {
        var orders = new List<RemoteOrder>();
        var url = (string?)$"{ApiRoot()}/orders.json";
        var query = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["status"] = "any",
            ["limit"] = OrdersPageSize.ToString(CultureInfo.InvariantCulture),
        };
        if (since is { } from)
        {
            query["created_at_min"] = Iso(from);
        }

        for (var page = 1; url is not null && page <= MaxPages; page++)
        {
            var reply = EnsureSuccess(await SendAsync(HttpMethod.Get, url, query, body: null, "application/json", "orders", cancellationToken).ConfigureAwait(false), "orders");
            orders.AddRange(EcommerceJson.Items(EcommerceJson.Get(ParseJson(reply, "orders"), "orders")).Select(Normalize));

            // Cursor pagination: the next page URL already carries every parameter.
            url = reply.NextLink;
            query = [with(StringComparer.Ordinal)];
        }

        return orders;
    }

    /// <inheritdoc/>
    public override async Task<StockPushOutcome> PushStockAsync(StockTarget target, decimal quantity, CancellationToken cancellationToken)
    {
        if (target.Extra.GetValueOrDefault("inventory_item_id") is not { Length: > 0 } inventoryItemId)
        {
            return StockPushOutcome.Skipped;
        }

        await SetInventoryLevelAsync(inventoryItemId, quantity, cancellationToken).ConfigureAwait(false);
        return StockPushOutcome.Done();
    }

    /// <inheritdoc/>
    public override async Task<IReadOnlyList<PushProductResult>> PushProductsAsync(IReadOnlyList<PushProduct> products, CancellationToken cancellationToken)
    {
        var results = new List<PushProductResult>(products.Count);
        foreach (var product in products)
        {
            var variants = product.IsVariable
                ? product.Variants
                : [new PushVariant(product.LocalId, product.Sku, product.Price, product.Stock, new Dictionary<string, string>(StringComparer.Ordinal))];
            var optionNames = product.IsVariable ? variants[0].Attributes.Keys.ToList() : [];
            var created = EcommerceJson.Obj(EcommerceJson.Get(
                await JsonAsync(HttpMethod.Post, $"{ApiRoot()}/products.json", query: null, ProductPayload(product, variants, optionNames), "product creation", cancellationToken).ConfigureAwait(false),
                "product"));
            var remoteVariants = EcommerceJson.Items(created["variants"]).ToDictionary(v => EcommerceJson.Str(EcommerceJson.Get(v, "sku")), v => v, StringComparer.Ordinal);
            var remoteId = EcommerceJson.Str(created["id"]);
            var variantResults = new List<PushVariantResult>();
            Dictionary<string, string?> extra = [with(StringComparer.Ordinal)];
            foreach (var variant in variants)
            {
                var remote = remoteVariants.GetValueOrDefault(variant.Sku);
                var inventoryItemId = EcommerceJson.Get(remote, "inventory_item_id") is { } item ? EcommerceJson.Str(item) : null;
                if (inventoryItemId is not null && !string.IsNullOrEmpty(Context.Setting("location_id")))
                {
                    await SetInventoryLevelAsync(inventoryItemId, variant.Stock, cancellationToken).ConfigureAwait(false);
                }

                if (product.IsVariable)
                {
                    variantResults.Add(new PushVariantResult(
                        variant.LocalId,
                        EcommerceJson.Str(EcommerceJson.Get(remote, "id")),
                        new Dictionary<string, string?>(StringComparer.Ordinal) { ["parent_remote_id"] = remoteId, ["inventory_item_id"] = inventoryItemId }));
                }
                else
                {
                    extra["variant_id"] = EcommerceJson.Get(remote, "id") is { } variantId ? EcommerceJson.Str(variantId) : null;
                    extra["inventory_item_id"] = inventoryItemId;
                }
            }

            results.Add(new PushProductResult(product.LocalId, remoteId, extra, variantResults));
        }

        return results;
    }

    /// <inheritdoc/>
    public override Task<IReadOnlyList<RemoteOrder>> HandleWebhookAsync(EcommerceWebhookCall call, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(call);
        var topic = call.Header("X-Shopify-Topic") ?? string.Empty;
        var body = BodyJson(call);
        IReadOnlyList<RemoteOrder> orders = topic.StartsWith("orders/", StringComparison.Ordinal) && EcommerceJson.Get(body, "id") is not null
            ? [Normalize(body)]
            : [];
        return Task.FromResult(orders);
    }

    /// <inheritdoc/>
    public override bool VerifyWebhookSignature(EcommerceWebhookCall call)
    {
        ArgumentNullException.ThrowIfNull(call);
        return SignatureMatches(BodyHmac(call, base64: true), call.Header("X-Shopify-Hmac-Sha256"));
    }

    /// <inheritdoc/>
    public override string? WebhookDeliveryId(EcommerceWebhookCall call)
    {
        ArgumentNullException.ThrowIfNull(call);
        return Identifier(call.Header("X-Shopify-Webhook-Id"));
    }

    /// <inheritdoc/>
    public override DateTime? WebhookTriggeredAt(EcommerceWebhookCall call)
    {
        ArgumentNullException.ThrowIfNull(call);
        return DateTimeOffset.TryParse(call.Header("X-Shopify-Triggered-At"), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var moment)
            ? moment.UtcDateTime
            : null;
    }

    /// <inheritdoc/>
    protected override string ApiRoot()
    {
        var root = string.IsNullOrEmpty(Context.ApiUrl) ? "https://" + ShopDomainOf() : Context.RequireApiRoot();
        return root.TrimEnd('/') + "/admin/api/" + (Context.Setting("api_version") ?? DefaultApiVersion);
    }

    /// <inheritdoc/>
    protected override void Authenticate(HttpRequestMessage request)
    {
        ArgumentNullException.ThrowIfNull(request);
        request.Headers.Add("X-Shopify-Access-Token", Context.Credential("access_token"));
        request.Headers.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
    }

    private static decimal TaxRateOf(JsonNode? lines) =>
        EcommerceJson.Items(lines).Sum(line => EcommerceJson.Dec(EcommerceJson.Get(line, "rate"))) * 100m;

    private static decimal WithoutTax(decimal amount, decimal rate, bool taxesIncluded) =>
        Math.Round(taxesIncluded ? amount / (1 + (rate / 100m)) : amount, 4, MidpointRounding.AwayFromZero);

    private static JsonObject ProductPayload(PushProduct product, IReadOnlyList<PushVariant> variants, IReadOnlyList<string> optionNames)
    {
        var rows = new JsonArray();
        foreach (var variant in variants)
        {
            var row = new JsonObject { ["sku"] = variant.Sku, ["price"] = Money(variant.Price), ["inventory_management"] = "shopify" };
            for (var index = 0; index < optionNames.Count; index++)
            {
                row["option" + (index + 1).ToString(CultureInfo.InvariantCulture)] = variant.Attributes.GetValueOrDefault(optionNames[index], string.Empty);
            }

            rows.Add(row);
        }

        var payload = new JsonObject { ["title"] = product.Name, ["body_html"] = product.Description, ["variants"] = rows };
        if (optionNames.Count > 0)
        {
            payload["options"] = new JsonArray([.. optionNames.Select(name => (JsonNode?)new JsonObject { ["name"] = name })]);
        }

        return new JsonObject { ["product"] = payload };
    }

    private static string RawStatus(bool cancelled, string financial, bool fulfilled)
    {
        var settled = fulfilled ? financial + "+fulfilled" : financial;
        return cancelled ? "cancelled" : settled;
    }

    private static string CanonicalStatus(JsonNode? order, string financial, bool fulfilled)
    {
        var cancelled = EcommerceJson.Filled(EcommerceJson.Get(order, "cancelled_at"))
            || string.Equals(financial, "refunded", StringComparison.Ordinal)
            || string.Equals(financial, "voided", StringComparison.Ordinal);
        var settled = SettledStatuses.Contains(financial, StringComparer.Ordinal);
        return (cancelled, settled, fulfilled) switch
        {
            (true, _, _) => CanonicalOrderStatuses.Cancelled,
            (_, false, _) => CanonicalOrderStatuses.Pending,
            (_, _, true) => CanonicalOrderStatuses.Completed,
            _ => CanonicalOrderStatuses.Processing,
        };
    }

    private static RemoteOrderLine ProductLine(JsonNode? item, bool taxesIncluded)
    {
        var quantity = EcommerceJson.Dec(EcommerceJson.Get(item, "quantity"));
        var rate = TaxRateOf(EcommerceJson.Get(item, "tax_lines"));
        var discount = EcommerceJson.Items(EcommerceJson.Get(item, "discount_allocations")).Sum(d => EcommerceJson.Dec(EcommerceJson.Get(d, "amount")));
        var unit = quantity > 0 ? ((EcommerceJson.Dec(EcommerceJson.Get(item, "price")) * quantity) - discount) / quantity : 0m;
        var sku = EcommerceJson.Str(EcommerceJson.Get(item, "sku"));
        var name = EcommerceJson.Str(EcommerceJson.Get(item, "name"));
        return new RemoteOrderLine(
            RemoteProductId: EcommerceJson.Filled(EcommerceJson.Get(item, "product_id")) ? EcommerceJson.Str(EcommerceJson.Get(item, "product_id")) : null,
            RemoteVariantId: EcommerceJson.Filled(EcommerceJson.Get(item, "variant_id")) ? EcommerceJson.Str(EcommerceJson.Get(item, "variant_id")) : null,
            Sku: sku.Length > 0 ? sku : null,
            Name: (name.Length > 0 ? name : EcommerceJson.Str(EcommerceJson.Get(item, "title"))).Trim(),
            Quantity: quantity,
            UnitPrice: WithoutTax(unit, rate, taxesIncluded),
            TaxRate: Math.Round(rate, 2, MidpointRounding.AwayFromZero));
    }

    private static RemoteOrderLine ShippingLine(JsonNode? shipping, bool taxesIncluded)
    {
        var rate = TaxRateOf(EcommerceJson.Get(shipping, "tax_lines"));
        var discounted = EcommerceJson.Get(shipping, "discounted_price");
        var gross = EcommerceJson.Dec(discounted ?? EcommerceJson.Get(shipping, "price"));
        return new RemoteOrderLine(
            RemoteProductId: null,
            RemoteVariantId: null,
            Sku: null,
            Name: string.Empty,
            Quantity: 1m,
            UnitPrice: WithoutTax(gross, rate, taxesIncluded),
            TaxRate: Math.Round(rate, 2, MidpointRounding.AwayFromZero),
            ShippingMethod: EcommerceJson.Str(EcommerceJson.Get(shipping, "title")));
    }

    private string ShopDomainOf()
    {
        var domain = Context.Credential("shop_domain").ToLowerInvariant();
        return ShopDomain.IsBareHost(domain) ? domain : throw EcommerceException.Because(EcommerceException.InvalidUrl);
    }

    private async Task SetInventoryLevelAsync(string inventoryItemId, decimal quantity, CancellationToken cancellationToken)
    {
        var locationId = Context.Setting("location_id") ?? throw EcommerceException.Because(EcommerceException.MissingConfiguration, "field", "settings.location_id");
        var body = new JsonObject
        {
            ["location_id"] = long.Parse(locationId, CultureInfo.InvariantCulture),
            ["inventory_item_id"] = long.Parse(inventoryItemId, CultureInfo.InvariantCulture),
            ["available"] = StockQuantity(quantity),
        };
        _ = await JsonAsync(HttpMethod.Post, $"{ApiRoot()}/inventory_levels/set.json", query: null, body, "stock update", cancellationToken).ConfigureAwait(false);
    }

    private RemoteOrder Normalize(JsonNode? order)
    {
        var taxesIncluded = EcommerceJson.Filled(EcommerceJson.Get(order, "taxes_included"));
        var customer = EcommerceJson.Obj(EcommerceJson.Get(order, "customer"));
        var billing = EcommerceJson.Obj(EcommerceJson.Get(order, "billing_address"));
        var lines = new List<RemoteOrderLine>();
        lines.AddRange(EcommerceJson.Items(EcommerceJson.Get(order, "line_items")).Select(item => ProductLine(item, taxesIncluded)));
        lines.AddRange(EcommerceJson.Items(EcommerceJson.Get(order, "shipping_lines")).Select(shipping => ShippingLine(shipping, taxesIncluded)));
        var financial = EcommerceJson.StrOr(EcommerceJson.Get(order, "financial_status"), "pending");
        var fulfilled = string.Equals(EcommerceJson.Str(EcommerceJson.Get(order, "fulfillment_status")), "fulfilled", StringComparison.Ordinal);
        var cancelled = EcommerceJson.Filled(EcommerceJson.Get(order, "cancelled_at"));
        var id = EcommerceJson.Str(EcommerceJson.Get(order, "id"));
        var email = EcommerceJson.StrOr(customer["email"], EcommerceJson.StrOr(EcommerceJson.Get(order, "email"), EcommerceJson.Str(EcommerceJson.Get(order, "contact_email"))));
        return new RemoteOrder(
            id,
            EcommerceJson.StrOr(EcommerceJson.Get(order, "name"), EcommerceJson.StrOr(EcommerceJson.Get(order, "order_number"), id)),
            RawStatus(cancelled, financial, fulfilled),
            CanonicalStatus(order, financial, fulfilled),
            EcommerceJson.StrOr(EcommerceJson.Get(order, "currency"), "EUR").ToUpperInvariant(),
            OrderDate(EcommerceJson.Str(EcommerceJson.Get(order, "created_at"))),
            new RemoteCustomer(
                EcommerceJson.Filled(customer["id"]) ? EcommerceJson.Str(customer["id"]) : null,
                email.Trim().ToLowerInvariant(),
                EcommerceJson.StrOr(customer["first_name"], EcommerceJson.Str(billing["first_name"])),
                EcommerceJson.StrOr(customer["last_name"], EcommerceJson.Str(billing["last_name"])),
                EcommerceJson.Str(billing["company"]),
                EcommerceJson.StrOr(customer["phone"], EcommerceJson.Str(billing["phone"])),
                new RemoteAddress(
                    $"{EcommerceJson.Str(billing["address1"])} {EcommerceJson.Str(billing["address2"])}".Trim(),
                    EcommerceJson.Str(billing["zip"]),
                    EcommerceJson.Str(billing["city"]),
                    EcommerceJson.StrOr(billing["province_code"], EcommerceJson.Str(billing["province"])),
                    EcommerceJson.Str(billing["country_code"]).ToUpperInvariant())),
            lines);
    }
}
