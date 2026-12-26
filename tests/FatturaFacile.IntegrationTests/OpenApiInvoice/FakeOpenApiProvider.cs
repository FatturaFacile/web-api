// <copyright file="FakeOpenApiProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json.Nodes;

namespace FatturaFacile.IntegrationTests.OpenApiInvoice;

/// <summary>An in-memory stand-in of the OpenAPI.com company configurations. Nothing leaves the process.</summary>
public sealed class FakeOpenApiProvider : HttpMessageHandler
{
    private readonly Lock _gate = new();
#pragma warning disable IDE0028 // The dictionary needs its comparer.
    private readonly Dictionary<string, JsonObject> _rows = new(StringComparer.Ordinal);
#pragma warning restore IDE0028
    private readonly List<string> _requests = [];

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

    /// <summary>Gets or sets the status every following call fails with.</summary>
    public HttpStatusCode? FailWith { get; set; }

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

    private async Task<HttpResponseMessage> AnswerAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var body = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
        var segments = request.RequestUri!.AbsolutePath.Trim('/').Split('/');
        var country = segments[0][..2];
        lock (_gate)
        {
            _requests.Add(request.Method + " " + request.RequestUri.AbsolutePath);
            LastBody = body ?? LastBody;
            return Gate(request.Headers.Authorization?.Parameter)
                ?? Route(request.Method, country, segments.Length > 1 ? Uri.UnescapeDataString(segments[1]) : null, body);
        }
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
