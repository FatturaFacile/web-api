// <copyright file="PrestaShopDriver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json.Nodes;
using System.Xml;
using System.Xml.Linq;
using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Domain.Ecommerce;

namespace FatturaFacile.Infrastructure.Ecommerce;

/// <summary>
/// PrestaShop Webservice. The API key is the HTTP Basic user name (empty password). Reads use "output_format=JSON",
/// writes send XML as the webservice requires. Products map to products and variants to combinations; stock lives in
/// "stock_availables". PrestaShop has no native webhooks: a relay or module posts {"event": "order.created",
/// "id_order": 12} signed with the hexadecimal HMAC-SHA256 of the body in "X-Presta-Signature", and the order is read
/// back.
/// </summary>
/// <param name="client">The guarded HTTP client.</param>
/// <param name="context">The channel with its revealed credentials.</param>
/// <param name="clock">The clock.</param>
internal sealed class PrestaShopDriver(HttpClient client, EcommerceChannelContext context, TimeProvider clock) : EcommerceDriverBase(client, context, clock)
{
    private const int DefaultLanguageId = 1;
    private const int DefaultCategoryId = 2;

    private static readonly string[] ProcessingStates = ["2", "3", "9", "11", "12"];
    private static readonly string[] CompletedStates = ["4", "5"];
    private static readonly string[] CancelledStates = ["6", "7", "8"];

    private readonly Dictionary<string, JsonObject> _remote = [with(StringComparer.Ordinal)];

    private int LanguageId => ToInt(Context.Setting("language_id")) is var id and > 0 ? id : DefaultLanguageId;

    private int CategoryId => ToInt(Context.Setting("category_id")) is var id and > 0 ? id : DefaultCategoryId;

    /// <inheritdoc/>
    public override Task<bool> TestConnectionAsync(CancellationToken cancellationToken) =>
        ProbeAsync(ApiRoot(), new Dictionary<string, string>(StringComparer.Ordinal) { ["output_format"] = "JSON" }, cancellationToken);

    /// <inheritdoc/>
    public override async Task<IReadOnlyList<RemoteOrder>> PullOrdersAsync(DateTime? since, CancellationToken cancellationToken)
    {
        var orders = new List<RemoteOrder>();
        for (var page = 0; page < MaxPages; page++)
        {
            var query = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["display"] = "full",
                ["sort"] = "[id_ASC]",
                ["limit"] = $"{(page * PageSize).ToString(CultureInfo.InvariantCulture)},{PageSize.ToString(CultureInfo.InvariantCulture)}",
            };
            if (since is { } from)
            {
                query["filter[date_add]"] = "[" + from.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) + ",9999-12-31 23:59:59]";
                query["date"] = "1";
            }

            var batch = EcommerceJson.Items(EcommerceJson.Get(await GetJsonAsync("orders", query, cancellationToken).ConfigureAwait(false), "orders"));
            foreach (var order in batch)
            {
                orders.Add(await NormalizeAsync(order, cancellationToken).ConfigureAwait(false));
            }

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
        var isVariant = string.Equals(target.EntityType, EcommerceEntityTypes.ProductVariant, StringComparison.Ordinal);
        var productId = ToInt(target.Extra.GetValueOrDefault("product_id") ?? (isVariant ? target.Extra.GetValueOrDefault("parent_remote_id") : target.RemoteId));
        var attributeId = ToInt(target.Extra.GetValueOrDefault("attribute_id") ?? (isVariant ? target.RemoteId : null));
        var known = ToInt(target.Extra.GetValueOrDefault("stock_available_id"));
        Dictionary<string, string?> learned = [with(StringComparer.Ordinal)];
        if (known <= 0)
        {
            known = await LookupStockAvailableIdAsync(productId, attributeId, cancellationToken).ConfigureAwait(false);
            learned["stock_available_id"] = known.ToString(CultureInfo.InvariantCulture);
            learned["product_id"] = productId.ToString(CultureInfo.InvariantCulture);
            learned["attribute_id"] = attributeId.ToString(CultureInfo.InvariantCulture);
        }

        await PutStockAsync(known, productId, attributeId, StockQuantity(quantity), cancellationToken).ConfigureAwait(false);
        return StockPushOutcome.Done(learned);
    }

    /// <inheritdoc/>
    public override async Task<IReadOnlyList<PushProductResult>> PushProductsAsync(IReadOnlyList<PushProduct> products, CancellationToken cancellationToken)
    {
        var results = new List<PushProductResult>(products.Count);
        foreach (var product in products)
        {
            var productId = await CreateProductAsync(product, cancellationToken).ConfigureAwait(false);
            var id = productId.ToString(CultureInfo.InvariantCulture);
            Dictionary<string, string?> extra = [with(StringComparer.Ordinal)];
            extra["product_id"] = id;
            extra["attribute_id"] = "0";
            var variants = new List<PushVariantResult>();
            if (!product.IsVariable)
            {
                extra["stock_available_id"] = await InitialStockAsync(productId, 0, product.Stock, cancellationToken).ConfigureAwait(false);
            }

            foreach (var variant in product.Variants)
            {
                variants.Add(await CreateCombinationAsync(product, variant, productId, cancellationToken).ConfigureAwait(false));
            }

            results.Add(new PushProductResult(product.LocalId, id, extra, variants));
        }

        return results;
    }

    /// <inheritdoc/>
    public override async Task<IReadOnlyList<RemoteOrder>> HandleWebhookAsync(EcommerceWebhookCall call, CancellationToken cancellationToken)
    {
        var body = BodyJson(call);
        var orderId = (int)EcommerceJson.Dec(EcommerceJson.Get(body, "id_order"));
        if (!EcommerceJson.Str(EcommerceJson.Get(body, "event")).StartsWith("order.", StringComparison.Ordinal) || orderId <= 0)
        {
            return [];
        }

        var order = EcommerceJson.Get(await GetJsonAsync($"orders/{orderId.ToString(CultureInfo.InvariantCulture)}", query: null, cancellationToken).ConfigureAwait(false), "order");
        return order is JsonObject
            ? [await NormalizeAsync(order, cancellationToken).ConfigureAwait(false)]
            : throw EcommerceException.Because(EcommerceException.InvalidResponse, "operation", "order");
    }

    /// <inheritdoc/>
    public override bool VerifyWebhookSignature(EcommerceWebhookCall call)
    {
        ArgumentNullException.ThrowIfNull(call);
        return SignatureMatches(BodyHmac(call, base64: false), call.Header("X-Presta-Signature"));
    }

    /// <inheritdoc/>
    protected override string ApiRoot() => Context.RequireApiRoot() + "/api";

    /// <inheritdoc/>
    protected override void Authenticate(HttpRequestMessage request)
    {
        ArgumentNullException.ThrowIfNull(request);
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes(Context.Credential("api_key") + ":")));
    }

    private static int ToInt(string? value) => int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) ? number : 0;

    private static string CanonicalStatus(string state)
    {
        if (ProcessingStates.Contains(state, StringComparer.Ordinal))
        {
            return CanonicalOrderStatuses.Processing;
        }

        if (CompletedStates.Contains(state, StringComparer.Ordinal))
        {
            return CanonicalOrderStatuses.Completed;
        }

        var cancelled = CancelledStates.Contains(state, StringComparer.Ordinal);
        return cancelled ? CanonicalOrderStatuses.Cancelled : CanonicalOrderStatuses.Pending;
    }

    private static string Document(string resource, params XElement[] fields) =>
        "<?xml version=\"1.0\" encoding=\"UTF-8\"?>"
        + new XElement("prestashop", new XAttribute(XNamespace.Xmlns + "xlink", "http://www.w3.org/1999/xlink"), new XElement(resource, fields)).ToString(SaveOptions.DisableFormatting);

    private static RemoteOrderLine ProductLine(JsonNode? row)
    {
        var net = EcommerceJson.Dec(EcommerceJson.Get(row, "unit_price_tax_excl"));
        var gross = EcommerceJson.Dec(EcommerceJson.Get(row, "unit_price_tax_incl"));
        var sku = EcommerceJson.Str(EcommerceJson.Get(row, "product_reference"));
        return new RemoteOrderLine(
            RemoteProductId: EcommerceJson.Get(row, "product_id") is { } productId ? EcommerceJson.Str(productId) : null,
            RemoteVariantId: EcommerceJson.Dec(EcommerceJson.Get(row, "product_attribute_id")) > 0 ? EcommerceJson.Str(EcommerceJson.Get(row, "product_attribute_id")) : null,
            Sku: sku.Length > 0 ? sku : null,
            Name: EcommerceJson.Str(EcommerceJson.Get(row, "product_name")),
            Quantity: EcommerceJson.Dec(EcommerceJson.Get(row, "product_quantity")),
            UnitPrice: net,
            TaxRate: TaxRate(net, gross - net));
    }

    private static RemoteOrderLine ShippingLine(JsonNode? order, decimal net)
    {
        var gross = EcommerceJson.Get(order, "total_shipping_tax_incl") is { } incl ? EcommerceJson.Dec(incl) : net;
        return new RemoteOrderLine(
            RemoteProductId: null,
            RemoteVariantId: null,
            Sku: null,
            Name: string.Empty,
            Quantity: 1m,
            UnitPrice: net,
            TaxRate: TaxRate(net, gross - net),
            ShippingMethod: string.Empty);
    }

    private static string? XmlId(string body, string element)
    {
        try
        {
            return XDocument.Parse(body).Root?.Element(element)?.Element("id")?.Value.Trim();
        }
        catch (XmlException)
        {
            return null;
        }
    }

    private XElement Lang(string tag, string text) => new(tag, new XElement("language", new XAttribute("id", LanguageId), text));

    private Task<JsonNode> GetJsonAsync(string path, Dictionary<string, string>? query, CancellationToken cancellationToken)
    {
        var parameters = query is null ? [with(StringComparer.Ordinal)] : new Dictionary<string, string>(query, StringComparer.Ordinal);
        parameters["output_format"] = "JSON";
        return JsonAsync(HttpMethod.Get, $"{ApiRoot()}/{path}", parameters, body: null, path, cancellationToken);
    }

    private async Task<JsonObject> RemoteAsync(string resource, int id, string key, CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return [];
        }

        var cacheKey = $"{resource}.{id.ToString(CultureInfo.InvariantCulture)}";
        if (!_remote.TryGetValue(cacheKey, out var record))
        {
            record = EcommerceJson.Obj(EcommerceJson.Get(await GetJsonAsync($"{resource}/{id.ToString(CultureInfo.InvariantCulture)}", query: null, cancellationToken).ConfigureAwait(false), key));
            _remote[cacheKey] = record;
        }

        return record;
    }

    private async Task<int> CreateAsync(string resource, string xml, string element, CancellationToken cancellationToken)
    {
        var reply = EnsureSuccess(await SendAsync(HttpMethod.Post, $"{ApiRoot()}/{resource}", query: null, xml, "application/xml", element + " creation", cancellationToken).ConfigureAwait(false), element + " creation");
        return ToInt(XmlId(reply.Body, element)) is var id and > 0
            ? id
            : throw EcommerceException.Because(EcommerceException.InvalidResponse, "operation", element + " creation");
    }

    private Task<int> CreateProductAsync(PushProduct product, CancellationToken cancellationToken)
    {
        var categoryId = CategoryId;
        var xml = Document(
            "product",
            Lang("name", product.Name),
            Lang("description", product.Description),
            new XElement("reference", product.Sku),
            new XElement("price", Money(product.Price, 6)),
            new XElement("active", 1),
            new XElement("state", 1),
            new XElement("minimal_quantity", 1),
            new XElement("id_category_default", categoryId),
            new XElement("associations", new XElement("categories", new XElement("category", new XElement("id", categoryId)))));
        return CreateAsync("products", xml, "product", cancellationToken);
    }

    private async Task<PushVariantResult> CreateCombinationAsync(PushProduct product, PushVariant variant, int productId, CancellationToken cancellationToken)
    {
        var xml = Document(
            "combination",
            new XElement("id_product", productId),
            new XElement("reference", variant.Sku),
            new XElement("price", Money(variant.Price - product.Price, 6)),
            new XElement("minimal_quantity", 1));
        var combinationId = await CreateAsync("combinations", xml, "combination", cancellationToken).ConfigureAwait(false);
        return new PushVariantResult(
            variant.LocalId,
            combinationId.ToString(CultureInfo.InvariantCulture),
            new Dictionary<string, string?>(StringComparer.Ordinal)
            {
                ["parent_remote_id"] = productId.ToString(CultureInfo.InvariantCulture),
                ["product_id"] = productId.ToString(CultureInfo.InvariantCulture),
                ["attribute_id"] = combinationId.ToString(CultureInfo.InvariantCulture),
                ["stock_available_id"] = await InitialStockAsync(productId, combinationId, variant.Stock, cancellationToken).ConfigureAwait(false),
            });
    }

    private async Task<int> LookupStockAvailableIdAsync(int productId, int attributeId, CancellationToken cancellationToken)
    {
        var query = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["display"] = "[id]",
            ["filter[id_product]"] = productId.ToString(CultureInfo.InvariantCulture),
            ["filter[id_product_attribute]"] = attributeId.ToString(CultureInfo.InvariantCulture),
        };
        var found = EcommerceJson.Items(EcommerceJson.Get(await GetJsonAsync("stock_availables", query, cancellationToken).ConfigureAwait(false), "stock_availables"));
        return found.Count > 0 && (int)EcommerceJson.Dec(EcommerceJson.Get(found[0], "id")) is var id and > 0
            ? id
            : throw EcommerceException.Because(EcommerceException.InvalidResponse, "operation", "stock_availables");
    }

    private async Task<string> InitialStockAsync(int productId, int attributeId, decimal quantity, CancellationToken cancellationToken)
    {
        var id = await LookupStockAvailableIdAsync(productId, attributeId, cancellationToken).ConfigureAwait(false);
        await PutStockAsync(id, productId, attributeId, StockQuantity(quantity), cancellationToken).ConfigureAwait(false);
        return id.ToString(CultureInfo.InvariantCulture);
    }

    private async Task PutStockAsync(int stockAvailableId, int productId, int attributeId, int quantity, CancellationToken cancellationToken)
    {
        var xml = Document(
            "stock_available",
            new XElement("id", stockAvailableId),
            new XElement("id_product", productId),
            new XElement("id_product_attribute", attributeId),
            new XElement("quantity", quantity),
            new XElement("depends_on_stock", 0),
            new XElement("out_of_stock", 2));
        _ = EnsureSuccess(
            await SendAsync(HttpMethod.Put, $"{ApiRoot()}/stock_availables/{stockAvailableId.ToString(CultureInfo.InvariantCulture)}", query: null, xml, "application/xml", "stock update", cancellationToken).ConfigureAwait(false),
            "stock update");
    }

    private async Task<RemoteOrder> NormalizeAsync(JsonNode? order, CancellationToken cancellationToken)
    {
        var lines = new List<RemoteOrderLine>();
        var rows = EcommerceJson.Get(EcommerceJson.Get(order, "associations"), "order_rows");
        lines.AddRange(EcommerceJson.Items(rows).Select(ProductLine));
        var shippingNet = EcommerceJson.Dec(EcommerceJson.Get(order, "total_shipping_tax_excl"));
        if (shippingNet > 0)
        {
            lines.Add(ShippingLine(order, shippingNet));
        }

        var state = EcommerceJson.StrOr(EcommerceJson.Get(order, "current_state"), "1");
        var customer = await RemoteAsync("customers", (int)EcommerceJson.Dec(EcommerceJson.Get(order, "id_customer")), "customer", cancellationToken).ConfigureAwait(false);
        var address = await RemoteAsync("addresses", (int)EcommerceJson.Dec(EcommerceJson.Get(order, "id_address_invoice")), "address", cancellationToken).ConfigureAwait(false);
        var country = await RemoteAsync("countries", (int)EcommerceJson.Dec(address["id_country"]), "country", cancellationToken).ConfigureAwait(false);
        var currency = await RemoteAsync("currencies", (int)EcommerceJson.Dec(EcommerceJson.Get(order, "id_currency")), "currency", cancellationToken).ConfigureAwait(false);
        var id = EcommerceJson.Str(EcommerceJson.Get(order, "id"));
        return new RemoteOrder(
            id,
            EcommerceJson.StrOr(EcommerceJson.Get(order, "reference"), id),
            state,
            CanonicalStatus(state),
            EcommerceJson.StrOr(currency["iso_code"], Context.Setting("currency") ?? "EUR").ToUpperInvariant(),
            OrderDate(EcommerceJson.Str(EcommerceJson.Get(order, "date_add"))),
            new RemoteCustomer(
                customer["id"] is { } customerId ? EcommerceJson.Str(customerId) : null,
                EcommerceJson.Str(customer["email"]).Trim().ToLowerInvariant(),
                EcommerceJson.StrOr(customer["firstname"], EcommerceJson.Str(address["firstname"])),
                EcommerceJson.StrOr(customer["lastname"], EcommerceJson.Str(address["lastname"])),
                EcommerceJson.StrOr(address["company"], EcommerceJson.Str(customer["company"])),
                EcommerceJson.StrOr(address["phone"], EcommerceJson.Str(address["phone_mobile"])),
                new RemoteAddress(
                    $"{EcommerceJson.Str(address["address1"])} {EcommerceJson.Str(address["address2"])}".Trim(),
                    EcommerceJson.Str(address["postcode"]),
                    EcommerceJson.Str(address["city"]),
                    string.Empty,
                    EcommerceJson.Str(country["iso_code"]).ToUpperInvariant())),
            lines);
    }
}
