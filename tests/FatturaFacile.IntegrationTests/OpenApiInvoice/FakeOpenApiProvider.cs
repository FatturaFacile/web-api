// <copyright file="FakeOpenApiProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json.Nodes;

namespace FatturaFacile.IntegrationTests.OpenApiInvoice;

/// <summary>An in-memory stand-in of the OpenAPI.com company configurations, cashiers, stores, French reporting, receipts and invoices. Nothing leaves the process.</summary>
public sealed class FakeOpenApiProvider : HttpMessageHandler
{
    private readonly Lock _gate = new();
#pragma warning disable IDE0028 // The dictionary needs its comparer.
    private readonly Dictionary<string, JsonObject> _rows = new(StringComparer.Ordinal);
#pragma warning restore IDE0028
    private readonly List<string> _requests = [];
    private readonly List<JsonObject> _storeEvents = [];
    private readonly List<JsonObject> _reports = [];
    private readonly List<JsonObject> _receipts = [];
    private readonly List<JsonObject> _invoices = [];
#pragma warning disable IDE0028 // The dictionary needs its comparer.
    private readonly Dictionary<string, JsonObject> _cashiers = new(StringComparer.Ordinal);
#pragma warning restore IDE0028

    /// <summary>Gets the received calls as "METHOD path".</summary>
    public IReadOnlyList<string> Requests
    {
        get
        {
            lock (_gate)
            {
                return [.. _requests];
            }
        }
    }

    /// <summary>Gets the last request body.</summary>
    public string? LastBody { get; private set; }

    /// <summary>Gets the query string of the last call.</summary>
    public string? LastQuery { get; private set; }

    /// <summary>Gets or sets the status every following call fails with.</summary>
    public HttpStatusCode? FailWith { get; set; }

    /// <summary>Gets the signature user of the last call.</summary>
    public string? LastSignatureUser { get; private set; }

    /// <summary>Gets the content type of the last body.</summary>
    public string? LastContentType { get; private set; }

    /// <summary>Removes a remote configuration behind the back of the API.</summary>
    /// <param name="country">The country.</param>
    /// <param name="fiscalId">The fiscal identifier.</param>
    public void Forget(string country, string fiscalId)
    {
        lock (_gate)
        {
            _ = _rows.Remove(Key(country, fiscalId));
        }
    }

    /// <summary>Adds a cashier behind the back of the API.</summary>
    /// <param name="id">The remote identifier.</param>
    /// <param name="name">The name.</param>
    public void AddCashier(string id, string name)
    {
        lock (_gate)
        {
            _cashiers[id] = new JsonObject { ["id"] = id, ["name"] = name, ["email"] = "remote@alpha.example", ["fiscal_id"] = "01234567890" };
        }
    }

    /// <summary>Adds a store event behind the back of the API.</summary>
    /// <param name="id">The remote identifier.</param>
    /// <param name="storeId">The store.</param>
    public void AddStoreEvent(string id, string storeId)
    {
        lock (_gate)
        {
            _storeEvents.Add(new JsonObject
            {
                ["id"] = id,
                ["store_id"] = storeId,
                ["action"] = "close",
                ["pem_serial"] = "PEM-1",
                ["created_at"] = "2026-03-01T10:00:00Z",
                ["request_data"] = new JsonObject(),
                ["response"] = new JsonObject { ["ok"] = true },
            });
        }
    }

    /// <summary>Adds an invoice behind the back of the API.</summary>
    /// <param name="country">The country.</param>
    /// <param name="id">The remote identifier.</param>
    /// <param name="state">The state.</param>
    public void AddInvoice(string country, string id, string state)
    {
        lock (_gate)
        {
            _invoices.Add(new JsonObject
            {
                ["id"] = id,
                ["country"] = country,
                ["state"] = state,
                ["direction"] = "incoming",
                ["type"] = "TD01",
                ["document_number"] = "SUP-" + id,
                ["issue_date"] = "2026-03-02",
                ["total_amount_including_tax"] = 122,
                ["sender"] = new JsonObject { ["fiscal_id"] = "99999999999" },
                ["details"] = new JsonObject { ["sdi_status"] = "RC", ["sdi_message"] = "Delivered", ["sdi_update_date"] = "2026-03-03T08:00:00Z" },
                ["attachments"] = new JsonArray(new JsonObject { ["fileName"] = "a.pdf", ["mimeType"] = "application/pdf", ["fileSize"] = 3, ["downloadUrl"] = "https://files.openapi.com/a?sig=1" }),
            });
        }
    }

    /// <summary>Removes every remote cashier.</summary>
    public void ForgetCashiers()
    {
        lock (_gate)
        {
            _cashiers.Clear();
        }
    }

    /// <inheritdoc/>
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return AnswerAsync(request, cancellationToken);
    }

    private static string Key(string country, string fiscalId) => country + "/" + fiscalId;

    private static HttpResponseMessage Answer(HttpStatusCode status, JsonObject body) =>
        new(status) { Content = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json") };

    private static HttpResponseMessage Envelope(JsonNode? data) =>
        Answer(HttpStatusCode.OK, new JsonObject { ["success"] = true, ["data"] = data });

    private static HttpResponseMessage Store(HttpMethod method, string storeId, string[] segments, string? body)
    {
        if (segments.Length > 2)
        {
            var answer = new JsonObject { ["success"] = true, ["data"] = new JsonObject(), ["event_id"] = "event-" + storeId + "-" + segments[2] };
            return Answer(HttpStatusCode.OK, answer);
        }

        var sent = string.IsNullOrEmpty(body) ? [] : JsonNode.Parse(body)!.AsObject();
        sent["store_id"] = storeId;
        sent["status"] = method == HttpMethod.Delete ? "discarded" : "active";
        return Envelope(sent);
    }

    private static HttpResponseMessage Validation(string? body) => body?.Contains("REJECT", StringComparison.Ordinal) == true
        ? Answer(HttpStatusCode.UnprocessableEntity, new JsonObject { ["success"] = false, ["message"] = "Bad document", ["data"] = new JsonArray("line 1") })
        : Envelope(new JsonObject { ["valid"] = true, ["message"] = "ok" });

    private static HttpResponseMessage? Document(HttpRequestMessage request)
    {
        var asked = request.Method == HttpMethod.Get ? request.Content?.Headers.ContentType?.MediaType : null;
        var text = asked switch
        {
            "application/pdf" => "%PDF-1.7 fake",
            "application/xml" => "<FatturaElettronica/>",
            _ => null,
        };
        return text is null ? null : new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(text, Encoding.UTF8, asked) };
    }

    private static HttpResponseMessage Recorded(string? body)
    {
        var sent = JsonNode.Parse(body!)!.AsObject();
        var answer = new JsonObject
        {
            ["id"] = "recorded-" + Guid.NewGuid().ToString("N"),
            ["state"] = "RECEIVED",
            ["direction"] = sent.ContainsKey("fiscal_id") ? "incoming" : "outgoing",
            ["fiscal_id"] = sent["fiscal_id"]?.DeepClone(),
        };
        return Envelope(answer);
    }

    private async Task<HttpResponseMessage> AnswerAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var body = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
        var segments = request.RequestUri!.AbsolutePath.Trim('/').Split('/');
        var country = segments[0][..2];
        lock (_gate)
        {
            _requests.Add(request.Method + " " + request.RequestUri.AbsolutePath);
            LastBody = body ?? LastBody;
            LastContentType = request.Content?.Headers.ContentType?.MediaType ?? LastContentType;
            LastSignatureUser = request.Headers.TryGetValues("X-Signature-User", out var users) ? string.Join(',', users) : LastSignatureUser;
            LastQuery = request.RequestUri.Query;
            return Gate(request.Headers.Authorization?.Parameter)
                ?? Document(request)
                ?? Dispatch(request.Method, segments, country, body);
        }
    }

    private HttpResponseMessage Dispatch(HttpMethod method, string[] segments, string country, string? body)
    {
        var id = segments.Length > 1 ? Uri.UnescapeDataString(segments[1]) : null;
        return segments switch
        {
            ["IT-cashiers", ..] => Cashiers(method, id, body),
            ["IT-store", _, ..] => Store(method, id!, segments, body),
            ["IT-store-events"] => Envelope(new JsonArray([.. _storeEvents.Select(e => e.DeepClone())])),
            ["FR-ereporting", ..] => Ereporting(method, id, body),
            ["IT-receipts" or "IT-e-receipts", ..] => Receipts(method, segments, id, body),
            ["IT-invoices_validate"] => Validation(body),
            ["IT-invoices_import" or "IT-invoices_supplier_simulate"] => Recorded(body),
            [var path, _, "response"] when path.EndsWith("-invoices", StringComparison.Ordinal) => Envelope(new JsonObject()),
            [var path, _] when path.EndsWith("-invoices", StringComparison.Ordinal) => Invoice(method, id!),
            [var path] when path.EndsWith("-invoices", StringComparison.Ordinal) => Invoices(method, country),
            ["FR-payment-notifications"] => Envelope(new JsonObject { ["id"] = "payment-1", ["status"] = "accepted" }),
            { Length: > 2 } => Nested(method, country, id!, segments[2], body),
            _ => Route(method, country, id, body),
        };
    }

    private HttpResponseMessage Invoice(HttpMethod method, string id) =>
        method == HttpMethod.Get && _invoices.Find(i => string.Equals(i["id"]!.GetValue<string>(), id, StringComparison.Ordinal)) is { } row
            ? Envelope(row.DeepClone())
            : Answer(HttpStatusCode.NotFound, new JsonObject { ["success"] = false, ["message"] = "Unknown" });

    private HttpResponseMessage Invoices(HttpMethod method, string country)
    {
        if (method == HttpMethod.Get)
        {
            return Envelope(new JsonArray([.. _invoices.Where(i => string.Equals(i["country"]!.GetValue<string>(), country, StringComparison.Ordinal)).Select(i => i.DeepClone())]));
        }

        var id = "invoice-" + Guid.NewGuid().ToString("N");
        return string.Equals(country, "IT", StringComparison.Ordinal)
            ? Envelope(new JsonObject { ["id"] = id })
            : Envelope(new JsonObject { ["id"] = id, ["state"] = "SENT" });
    }

    private HttpResponseMessage Receipts(HttpMethod method, string[] segments, string? id, string? body)
    {
        var path = segments[0];
        if (id is null && method == HttpMethod.Get)
        {
            return Envelope(new JsonArray([.. _receipts.Where(r => string.Equals(r["path"]!.GetValue<string>(), path, StringComparison.Ordinal)).Select(r => r.DeepClone())]));
        }

        if (id is null)
        {
            var created = JsonNode.Parse(body!)!.AsObject();
            created["id"] = "receipt-" + Guid.NewGuid().ToString("N");
            created["path"] = path;
            created["type"] = "sale";
            created["status"] = "ready";
            created["document_number"] = "DCW-1";
            created["document_date"] = "2026-03-01T12:00:00Z";
            created["total_amount"] = "12.20";
            created["is_voidable"] = true;
            created["is_returnable"] = true;
            _receipts.Add(created);
            return Envelope(created.DeepClone());
        }

        var row = _receipts.Find(r => string.Equals(r["id"]!.GetValue<string>(), id, StringComparison.Ordinal));
        if (row is null)
        {
            return Answer(HttpStatusCode.NotFound, new JsonObject { ["success"] = false, ["message"] = "Unknown" });
        }

        if (segments.Length > 2)
        {
            return Envelope(new JsonArray(new JsonObject { ["id"] = 1, ["quantity"] = "1" }));
        }

        if (method == HttpMethod.Delete)
        {
            row["is_voidable"] = false;
            return Envelope(new JsonObject { ["id"] = id, ["type"] = "void", ["items"] = new JsonObject { ["id"] = "1" } });
        }

        if (method == HttpMethod.Patch)
        {
            // The return is another document; the sale stays as it was apart from its flag.
            row["is_returnable"] = false;
            return Envelope(new JsonObject { ["id"] = "return-" + id, ["type"] = "return", ["parent_receipt_id"] = id });
        }

        return Envelope(row.DeepClone());
    }

    private HttpResponseMessage Ereporting(HttpMethod method, string? id, string? body)
    {
        if (id is null && method == HttpMethod.Get)
        {
            return Envelope(new JsonArray([.. _reports.Select(r => r.DeepClone())]));
        }

        if (id is null)
        {
            var created = JsonNode.Parse(body!)!.AsObject();
            created["id"] = "report-" + Guid.NewGuid().ToString("N");
            created["state"] = "NEW";
            _reports.Add(created);
            return Envelope(created.DeepClone());
        }

        var row = _reports.Find(r => string.Equals(r["id"]!.GetValue<string>(), id, StringComparison.Ordinal));
        if (row is null)
        {
            return Answer(HttpStatusCode.NotFound, new JsonObject { ["success"] = false, ["message"] = "Unknown" });
        }

        row["state"] = "DONE";
        return Envelope(row.DeepClone());
    }

    private HttpResponseMessage Cashiers(HttpMethod method, string? id, string? body)
    {
        if (id is null && method == HttpMethod.Get)
        {
            return Envelope(new JsonArray([.. _cashiers.Values.Select(c => c.DeepClone())]));
        }

        if (id is null)
        {
            var created = JsonNode.Parse(body!)!.AsObject();
            var key = "cashier-" + Guid.NewGuid().ToString("N");
            created["id"] = key;
            created["status"] = "active";
            _cashiers[key] = created;
            return Envelope(created.DeepClone());
        }

        if (!_cashiers.TryGetValue(id, out var row))
        {
            return Answer(HttpStatusCode.NotFound, new JsonObject { ["success"] = false, ["message"] = "Unknown" });
        }

        if (method == HttpMethod.Delete)
        {
            _ = _cashiers.Remove(id);
            return Envelope(null);
        }

        return Envelope(row.DeepClone());
    }

    private HttpResponseMessage Nested(HttpMethod method, string country, string fiscalId, string part, string? body)
    {
        if (!_rows.TryGetValue(Key(country, fiscalId), out var row))
        {
            return Answer(HttpStatusCode.NotFound, new JsonObject { ["success"] = false, ["message"] = "Unknown" });
        }

        if (string.Equals(part, "stores", StringComparison.Ordinal))
        {
            row["stores"] = new JsonArray(JsonNode.Parse(body!));
            return Envelope(row.DeepClone());
        }

        if (method == HttpMethod.Delete)
        {
            _ = row.Remove("annuaire");
            return Envelope(null);
        }

        if (method == HttpMethod.Patch)
        {
            var sent = JsonNode.Parse(body!)!.AsObject();
            sent["status"] = "pending";
            row["annuaire"] = sent;
        }

        return Envelope(row["annuaire"]?.DeepClone() ?? new JsonObject());
    }

    private HttpResponseMessage? Gate(string? token) => (token, FailWith) switch
    {
        (not "sandbox-token-1234", _) => Answer(HttpStatusCode.Unauthorized, new JsonObject { ["success"] = false, ["message"] = "Wrong token" }),
        (_, { } status) => Answer(status, new JsonObject { ["success"] = false, ["message"] = "Provider says no", ["error"] = "E1" }),
        _ => null,
    };

    private HttpResponseMessage Route(HttpMethod method, string country, string? fiscalId, string? body)
    {
        var sent = body is null ? [] : JsonNode.Parse(body)!.AsObject();
        if (fiscalId is null && method == HttpMethod.Get)
        {
            return Envelope(new JsonArray([.. _rows.Where(r => r.Key.StartsWith(country, StringComparison.Ordinal)).Select(r => r.Value.DeepClone())]));
        }

        if (fiscalId is null)
        {
            sent["id"] = "remote-" + country;
            _rows[Key(country, sent["fiscal_id"]!.GetValue<string>())] = (JsonObject)sent.DeepClone();
            return Envelope(sent);
        }

        if (!_rows.TryGetValue(Key(country, fiscalId), out var row))
        {
            return Answer(HttpStatusCode.NotFound, new JsonObject { ["success"] = false, ["message"] = "Unknown" });
        }

        if (method == HttpMethod.Delete)
        {
            _ = _rows.Remove(Key(country, fiscalId));
            return Envelope(null);
        }

        foreach (var (name, value) in sent)
        {
            row[name] = value?.DeepClone();
        }

        return Envelope(row.DeepClone());
    }
}
