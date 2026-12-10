// <copyright file="WooCommerceDriver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net.Http.Headers;
using System.Text;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Domain.Ecommerce;

namespace FatturaFacile.Infrastructure.Ecommerce;

/// <summary>
/// WooCommerce / WordPress REST API v3. The consumer key and secret go in HTTP Basic authentication and the webhooks
/// are signed with HMAC-SHA256 (base 64) in "X-WC-Webhook-Signature". Variable products and their variations are
/// supported.
/// </summary>
/// <param name="client">The guarded HTTP client.</param>
/// <param name="context">The channel with its revealed credentials.</param>
/// <param name="clock">The clock.</param>
internal sealed class WooCommerceDriver(HttpClient client, EcommerceChannelContext context, TimeProvider clock) : EcommerceDriverBase(client, context, clock)
{
    /// <inheritdoc/>
    public override Task<bool> TestConnectionAsync(CancellationToken cancellationToken) =>
        ProbeAsync($"{ApiRoot()}/products", new Dictionary<string, string>(StringComparer.Ordinal) { ["per_page"] = "1" }, cancellationToken);

    /// <inheritdoc/>
    public override async Task<IReadOnlyList<RemoteOrder>> PullOrdersAsync(DateTime? since, CancellationToken cancellationToken)
    {
        var orders = new List<RemoteOrder>();
        for (var page = 1; page <= MaxPages; page++)
        {
            var query = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["per_page"] = PageSize.ToString(System.Globalization.CultureInfo.InvariantCulture),
                ["page"] = page.ToString(System.Globalization.CultureInfo.InvariantCulture),
                ["orderby"] = "date",
                ["order"] = "asc",
            };
            if (since is { } from)
            {
                query["after"] = Iso(from);
            }

            var batch = EcommerceJson.Items(await JsonAsync(HttpMethod.Get, $"{ApiRoot()}/orders", query, body: null, "orders", cancellationToken).ConfigureAwait(false));
            orders.AddRange(batch.Select(Normalize));
            if (batch.Count < PageSize)
            {
                break;
            }
        }

        return orders;
    }

    /// <inheritdoc/>
    public override async Task<StockPushOutcome> PushStockAsync(StockTarget target, decimal quantity, CancellationToken cancellationToken)
    {
        var url = $"{ApiRoot()}/products/{target.RemoteId}";
        if (string.Equals(target.EntityType, EcommerceEntityTypes.ProductVariant, StringComparison.Ordinal))
        {
            var parent = target.Extra.GetValueOrDefault("parent_remote_id") ?? throw EcommerceException.Because(EcommerceException.MissingConfiguration, "field", "parent_remote_id");
            url = $"{ApiRoot()}/products/{parent}/variations/{target.RemoteId}";
        }

        var body = new JsonObject { ["manage_stock"] = true, ["stock_quantity"] = StockQuantity(quantity) };
        _ = await JsonAsync(HttpMethod.Put, url, query: null, body, "stock update", cancellationToken).ConfigureAwait(false);
        return StockPushOutcome.Done();
    }

    /// <inheritdoc/>
    public override async Task<IReadOnlyList<PushProductResult>> PushProductsAsync(IReadOnlyList<PushProduct> products, CancellationToken cancellationToken)
    {
        var results = new List<PushProductResult>(products.Count);
        foreach (var product in products)
        {
            var payload = new JsonObject
            {
                ["name"] = product.Name,
                ["type"] = product.IsVariable ? "variable" : "simple",
                ["sku"] = product.Sku,
                ["description"] = product.Description,
                ["regular_price"] = Money(product.Price),
            };
            if (product.IsVariable)
            {
                payload["attributes"] = AttributeDefinitions(product.Variants);
            }
            else
            {
                payload["manage_stock"] = true;
                payload["stock_quantity"] = StockQuantity(product.Stock);
            }

            var created = await JsonAsync(HttpMethod.Post, $"{ApiRoot()}/products", query: null, payload, "product creation", cancellationToken).ConfigureAwait(false);
            var remoteId = EcommerceJson.Str(EcommerceJson.Get(created, "id"));
            var variants = new List<PushVariantResult>(product.Variants.Count);
            foreach (var variant in product.Variants)
            {
                var variation = await JsonAsync(HttpMethod.Post, $"{ApiRoot()}/products/{remoteId}/variations", query: null, VariationPayload(variant), "variation creation", cancellationToken).ConfigureAwait(false);
                variants.Add(new PushVariantResult(
                    variant.LocalId,
                    EcommerceJson.Str(EcommerceJson.Get(variation, "id")),
                    new Dictionary<string, string?>(StringComparer.Ordinal) { ["parent_remote_id"] = remoteId }));
            }

            results.Add(new PushProductResult(product.LocalId, remoteId, new Dictionary<string, string?>(StringComparer.Ordinal), variants));
        }

        return results;
    }

    /// <inheritdoc/>
    public override Task<IReadOnlyList<RemoteOrder>> HandleWebhookAsync(EcommerceWebhookCall call, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(call);

        // Only order topics carry an order; the creation "ping" and other topics are acknowledged and ignored.
        var topic = call.Header("X-WC-Webhook-Topic") ?? string.Empty;
        var body = BodyJson(call);
        IReadOnlyList<RemoteOrder> orders = topic.StartsWith("order.", StringComparison.Ordinal) && EcommerceJson.Get(body, "id") is not null
            ? [Normalize(body)]
            : [];
        return Task.FromResult(orders);
    }

    /// <inheritdoc/>
    public override string? WebhookDeliveryId(EcommerceWebhookCall call)
    {
        ArgumentNullException.ThrowIfNull(call);
        return Identifier(call.Header("X-WC-Webhook-Delivery-ID"));
    }

    /// <inheritdoc/>
    public override bool VerifyWebhookSignature(EcommerceWebhookCall call)
    {
        ArgumentNullException.ThrowIfNull(call);
        return SignatureMatches(BodyHmac(call, base64: true), call.Header("X-WC-Webhook-Signature"));
    }

    /// <inheritdoc/>
    protected override string ApiRoot() => Context.RequireApiRoot() + "/wp-json/wc/v3";

    /// <inheritdoc/>
    protected override void Authenticate(HttpRequestMessage request)
    {
        ArgumentNullException.ThrowIfNull(request);
        var token = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{Context.Credential("consumer_key")}:{Context.Credential("consumer_secret")}"));
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", token);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    private static JsonObject VariationPayload(PushVariant variant)
    {
        var attributes = new JsonArray();
        foreach (var (name, option) in variant.Attributes)
        {
            attributes.Add(new JsonObject { ["name"] = name, ["option"] = option });
        }

        return new JsonObject
        {
            ["sku"] = variant.Sku,
            ["regular_price"] = Money(variant.Price),
            ["manage_stock"] = true,
            ["stock_quantity"] = StockQuantity(variant.Stock),
            ["attributes"] = attributes,
        };
    }

    private static JsonArray AttributeDefinitions(IReadOnlyList<PushVariant> variants)
    {
        var options = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        foreach (var (name, option) in variants.SelectMany(v => v.Attributes))
        {
            if (!options.TryGetValue(name, out var values))
            {
                values = [];
                options[name] = values;
            }

            if (!values.Contains(option, StringComparer.Ordinal))
            {
                values.Add(option);
            }
        }

        var definitions = new JsonArray();
        foreach (var (name, values) in options)
        {
            definitions.Add(new JsonObject
            {
                ["name"] = name,
                ["visible"] = true,
                ["variation"] = true,
                ["options"] = new JsonArray([.. values.Select(v => (JsonNode?)JsonValue.Create(v))]),
            });
        }

        return definitions;
    }

    private static string CanonicalStatus(string status) => status switch
    {
        "processing" => CanonicalOrderStatuses.Processing,
        "completed" => CanonicalOrderStatuses.Completed,
        "cancelled" or "refunded" or "failed" => CanonicalOrderStatuses.Cancelled,
        _ => CanonicalOrderStatuses.Pending,
    };

    private static RemoteOrderLine ProductLine(JsonNode? item)
    {
        var quantity = EcommerceJson.Dec(EcommerceJson.Get(item, "quantity"));
        var net = EcommerceJson.Dec(EcommerceJson.Get(item, "total"));
        var sku = EcommerceJson.Str(EcommerceJson.Get(item, "sku"));
        return new RemoteOrderLine(
            RemoteProductId: EcommerceJson.Get(item, "product_id") is { } productId ? EcommerceJson.Str(productId) : null,
            RemoteVariantId: EcommerceJson.Filled(EcommerceJson.Get(item, "variation_id")) ? EcommerceJson.Str(EcommerceJson.Get(item, "variation_id")) : null,
            Sku: sku.Length > 0 ? sku : null,
            Name: EcommerceJson.Str(EcommerceJson.Get(item, "name")),
            Quantity: quantity,
            UnitPrice: quantity > 0 ? Math.Round(net / quantity, 4, MidpointRounding.AwayFromZero) : 0m,
            TaxRate: TaxRate(net, EcommerceJson.Dec(EcommerceJson.Get(item, "total_tax"))));
    }

    private static RemoteOrderLine ShippingLine(JsonNode? shipping)
    {
        var net = EcommerceJson.Dec(EcommerceJson.Get(shipping, "total"));
        return new RemoteOrderLine(
            RemoteProductId: null,
            RemoteVariantId: null,
            Sku: null,
            Name: string.Empty,
            Quantity: 1m,
            UnitPrice: net,
            TaxRate: TaxRate(net, EcommerceJson.Dec(EcommerceJson.Get(shipping, "total_tax"))),
            ShippingMethod: EcommerceJson.Str(EcommerceJson.Get(shipping, "method_title")));
    }

    private RemoteOrder Normalize(JsonNode? order)
    {
        var billing = EcommerceJson.Obj(EcommerceJson.Get(order, "billing"));
        var lines = new List<RemoteOrderLine>();
        lines.AddRange(EcommerceJson.Items(EcommerceJson.Get(order, "line_items")).Select(ProductLine));
        lines.AddRange(EcommerceJson.Items(EcommerceJson.Get(order, "shipping_lines")).Select(ShippingLine));
        var status = EcommerceJson.StrOr(EcommerceJson.Get(order, "status"), "pending");
        var id = EcommerceJson.Str(EcommerceJson.Get(order, "id"));
        var created = EcommerceJson.Str(EcommerceJson.Get(order, "date_created_gmt"));
        var customerId = EcommerceJson.Get(order, "customer_id");
        return new RemoteOrder(
            id,
            EcommerceJson.StrOr(EcommerceJson.Get(order, "number"), id),
            status,
            CanonicalStatus(status),
            EcommerceJson.StrOr(EcommerceJson.Get(order, "currency"), "EUR").ToUpperInvariant(),
            OrderDate(created.Length > 0 ? created : EcommerceJson.Str(EcommerceJson.Get(order, "date_created"))),
            new RemoteCustomer(
                EcommerceJson.Filled(customerId) ? EcommerceJson.Str(customerId) : null,
                EcommerceJson.Str(billing["email"]).Trim().ToLowerInvariant(),
                EcommerceJson.Str(billing["first_name"]),
                EcommerceJson.Str(billing["last_name"]),
                EcommerceJson.Str(billing["company"]),
                EcommerceJson.Str(billing["phone"]),
                new RemoteAddress(
                    $"{EcommerceJson.Str(billing["address_1"])} {EcommerceJson.Str(billing["address_2"])}".Trim(),
                    EcommerceJson.Str(billing["postcode"]),
                    EcommerceJson.Str(billing["city"]),
                    EcommerceJson.Str(billing["state"]),
                    EcommerceJson.Str(billing["country"]).ToUpperInvariant())),
            lines);
    }
}
