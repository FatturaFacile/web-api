// <copyright file="EcommerceDriverBase.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Ecommerce.Common;

namespace FatturaFacile.Infrastructure.Ecommerce;

/// <summary>
/// The plumbing shared by the platform drivers: HTTP calls with error handling, JSON reading and the signature helpers.
/// The HTTP client is the guarded one: the shop must resolve to public addresses and redirects are off.
/// </summary>
/// <param name="client">The guarded HTTP client.</param>
/// <param name="context">The channel with its revealed credentials.</param>
/// <param name="clock">The clock.</param>
internal abstract partial class EcommerceDriverBase(HttpClient client, EcommerceChannelContext context, TimeProvider clock) : IEcommerceDriver
{
    /// <summary>The number of records asked per page.</summary>
    protected const int PageSize = 100;

    /// <summary>The largest number of pages read in one pull.</summary>
    protected const int MaxPages = 20;

    private const int MaxHeaderLength = 200;

    /// <summary>Gets the channel the driver works for.</summary>
    protected EcommerceChannelContext Context { get; } = context ?? throw new ArgumentNullException(nameof(context));

    /// <summary>Gets today, in UTC.</summary>
    protected DateOnly Today => DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);

    [GeneratedRegex("<(?<url>[^>]+)>;\\s*rel=\"next\"", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex NextLinkPattern { get; }

    /// <inheritdoc/>
    public abstract Task<bool> TestConnectionAsync(CancellationToken cancellationToken);

    /// <inheritdoc/>
    public abstract Task<IReadOnlyList<RemoteOrder>> PullOrdersAsync(DateTime? since, CancellationToken cancellationToken);

    /// <inheritdoc/>
    public abstract Task<StockPushOutcome> PushStockAsync(StockTarget target, decimal quantity, CancellationToken cancellationToken);

    /// <inheritdoc/>
    public abstract Task<IReadOnlyList<PushProductResult>> PushProductsAsync(IReadOnlyList<PushProduct> products, CancellationToken cancellationToken);

    /// <inheritdoc/>
    public abstract Task<IReadOnlyList<RemoteOrder>> HandleWebhookAsync(EcommerceWebhookCall call, CancellationToken cancellationToken);

    /// <inheritdoc/>
    public abstract bool VerifyWebhookSignature(EcommerceWebhookCall call);

    /// <inheritdoc/>
    public virtual string? WebhookDeliveryId(EcommerceWebhookCall call) => null;

    /// <inheritdoc/>
    public virtual DateTime? WebhookTriggeredAt(EcommerceWebhookCall call) => null;

    /// <summary>Parses the body of a delivery as JSON.</summary>
    /// <param name="call">The delivery.</param>
    /// <returns>The parsed body, or null when it is not JSON.</returns>
    protected static JsonNode? BodyJson(EcommerceWebhookCall call)
    {
        ArgumentNullException.ThrowIfNull(call);
        try
        {
            return JsonNode.Parse(call.Body.Span);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>Converts a quantity to the whole units a shop takes, never negative.</summary>
    /// <param name="quantity">The quantity.</param>
    /// <returns>The units.</returns>
    protected static int StockQuantity(decimal quantity) => Math.Max(0, (int)Math.Round(quantity, MidpointRounding.AwayFromZero));

    /// <summary>Gets the tax rate in percent from the net and the tax amount of a line.</summary>
    /// <param name="net">The net amount.</param>
    /// <param name="tax">The tax amount.</param>
    /// <returns>The rate.</returns>
    protected static decimal TaxRate(decimal net, decimal tax) => net > 0 ? Math.Round(tax / net * 100m, 2, MidpointRounding.AwayFromZero) : 0m;

    /// <summary>Formats an amount with a fixed number of decimals and a dot.</summary>
    /// <param name="amount">The amount.</param>
    /// <param name="decimals">The number of decimals.</param>
    /// <returns>The text.</returns>
    protected static string Money(decimal amount, int decimals = 2) => amount.ToString("F" + decimals.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);

    /// <summary>Formats a moment as an ISO 8601 UTC timestamp with an explicit offset.</summary>
    /// <param name="moment">The moment.</param>
    /// <returns>The text.</returns>
    protected static string Iso(DateTime moment) =>
        DateTime.SpecifyKind(moment, DateTimeKind.Utc).ToString("yyyy-MM-dd'T'HH:mm:ss'+00:00'", CultureInfo.InvariantCulture);

    /// <summary>Compares an expected signature with the given one in constant time.</summary>
    /// <param name="expected">The expected signature.</param>
    /// <param name="given">The given signature.</param>
    /// <returns><see langword="true"/> when both are present and equal.</returns>
    protected static bool SignatureMatches(string expected, string? given)
    {
        ArgumentNullException.ThrowIfNull(expected);
        return expected.Length > 0 && !string.IsNullOrEmpty(given) && CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(given));
    }

    /// <summary>Limits a header value used as an identifier.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The value cut to 200 characters, or null when missing.</returns>
    protected static string? Identifier(string? value) => string.IsNullOrEmpty(value) ? null : value[..Math.Min(value.Length, MaxHeaderLength)];

    /// <summary>Requires the answer not to be an error.</summary>
    /// <param name="reply">The answer.</param>
    /// <param name="operation">The name of the operation, for the error message.</param>
    /// <returns>The same answer.</returns>
    /// <exception cref="EcommerceException">The shop answered 4xx or 5xx.</exception>
    protected static ShopReply EnsureSuccess(ShopReply reply, string operation)
    {
        ArgumentNullException.ThrowIfNull(reply);
        return reply.IsError
            ? throw new EcommerceException(EcommerceException.HttpError, new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = reply.Status, [nameof(operation)] = operation })
            : reply;
    }

    /// <summary>Parses the body of an answer as JSON.</summary>
    /// <param name="reply">The answer.</param>
    /// <param name="operation">The name of the operation, for the error message.</param>
    /// <returns>The parsed body.</returns>
    /// <exception cref="EcommerceException">The body is not a JSON object or array.</exception>
    protected static JsonNode ParseJson(ShopReply reply, string operation)
    {
        ArgumentNullException.ThrowIfNull(reply);
        try
        {
            var node = JsonNode.Parse(reply.Body);
            if (node is JsonObject or JsonArray)
            {
                return node;
            }
        }
        catch (JsonException)
        {
            // Reported below, like any body that is not a JSON document.
        }

        throw EcommerceException.Because(EcommerceException.InvalidResponse, nameof(operation), operation);
    }

    /// <summary>Gets the root URL of the platform API, without a trailing slash.</summary>
    /// <returns>The URL.</returns>
    protected abstract string ApiRoot();

    /// <summary>Applies the platform authentication to a request.</summary>
    /// <param name="request">The request.</param>
    protected abstract void Authenticate(HttpRequestMessage request);

    /// <summary>Reads the date of an order: the first ten characters of a timestamp, or today.</summary>
    /// <param name="value">The timestamp.</param>
    /// <returns>The date.</returns>
    protected DateOnly OrderDate(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value.Length >= 10 && DateOnly.TryParseExact(value[..10], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date : Today;
    }

    /// <summary>Computes the HMAC-SHA256 of the raw body with the secret of the channel.</summary>
    /// <param name="call">The delivery.</param>
    /// <param name="base64">Whether to encode the digest in base 64 instead of hexadecimal.</param>
    /// <returns>The digest, or an empty text when the channel has no secret.</returns>
    protected string BodyHmac(EcommerceWebhookCall call, bool base64)
    {
        ArgumentNullException.ThrowIfNull(call);
        if (string.IsNullOrEmpty(Context.WebhookSecret))
        {
            return string.Empty;
        }

        var digest = HMACSHA256.HashData(Encoding.UTF8.GetBytes(Context.WebhookSecret), call.Body.Span);
        return base64 ? Convert.ToBase64String(digest) : Convert.ToHexStringLower(digest);
    }

    /// <summary>Sends a request and reads the answer completely.</summary>
    /// <param name="method">The method.</param>
    /// <param name="url">The URL.</param>
    /// <param name="query">The query string parameters.</param>
    /// <param name="body">The body, or null.</param>
    /// <param name="contentType">The type of the body.</param>
    /// <param name="operation">The name of the operation, for the error message.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    /// <exception cref="EcommerceException">The shop cannot be reached.</exception>
    protected async Task<ShopReply> SendAsync(
        HttpMethod method,
        string url,
        IReadOnlyDictionary<string, string>? query,
        string? body,
        string contentType,
        string operation,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, WithQuery(url, query));
        Authenticate(request);
        if (body is not null)
        {
            request.Content = new StringContent(body, Encoding.UTF8, contentType);
        }

        try
        {
            using var response = await client.SendAsync(request, cancellationToken).ConfigureAwait(false);
            var text = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            return new ShopReply((int)response.StatusCode, text, NextLink(response));
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or InvalidOperationException or UriFormatException)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                throw;
            }

            throw EcommerceException.Because(EcommerceException.ConnectionFailed, nameof(operation), operation);
        }
    }

    /// <summary>Sends a JSON request and returns the parsed answer.</summary>
    /// <param name="method">The method.</param>
    /// <param name="url">The URL.</param>
    /// <param name="query">The query string parameters.</param>
    /// <param name="body">The JSON body, or null.</param>
    /// <param name="operation">The name of the operation, for the error message.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parsed answer.</returns>
    /// <exception cref="EcommerceException">The shop cannot be reached, answers an error or does not answer JSON.</exception>
    protected async Task<JsonNode> JsonAsync(HttpMethod method, string url, IReadOnlyDictionary<string, string>? query, JsonNode? body, string operation, CancellationToken cancellationToken)
    {
        var reply = await SendAsync(method, url, query, body?.ToJsonString(), "application/json", operation, cancellationToken).ConfigureAwait(false);
        return ParseJson(EnsureSuccess(reply, operation), operation);
    }

    /// <summary>Tells whether the shop answers a GET with a success, without ever throwing for a shop that is unreachable.</summary>
    /// <param name="url">The URL.</param>
    /// <param name="query">The query string parameters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> for a 2xx answer.</returns>
    protected async Task<bool> ProbeAsync(string url, IReadOnlyDictionary<string, string>? query, CancellationToken cancellationToken)
    {
        try
        {
            return (await SendAsync(HttpMethod.Get, url, query, body: null, "application/json", "connection test", cancellationToken).ConfigureAwait(false)).IsSuccess;
        }
        catch (EcommerceException)
        {
            return false;
        }
    }

    private static string? NextLink(HttpResponseMessage response) =>
        response.Headers.TryGetValues("Link", out var values) && NextLinkPattern.Match(string.Join(',', values)) is { Success: true } match
            ? match.Groups["url"].Value
            : null;

    private static string WithQuery(string url, IReadOnlyDictionary<string, string>? query)
    {
        if (query is null || query.Count == 0)
        {
            return url;
        }

        var separator = url.Contains('?', StringComparison.Ordinal) ? '&' : '?';
        return url + separator + string.Join('&', query.Select(pair => $"{Uri.EscapeDataString(pair.Key)}={Uri.EscapeDataString(pair.Value)}"));
    }
}
