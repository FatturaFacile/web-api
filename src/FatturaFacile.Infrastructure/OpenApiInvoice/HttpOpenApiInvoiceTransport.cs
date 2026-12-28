// <copyright file="HttpOpenApiInvoiceTransport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.OpenApiInvoice;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.OpenApiInvoice;

/// <summary>
/// The typed HTTP client of the OpenAPI.com Invoice API. HTTP 429 is retried for every method; server and network
/// errors only for methods other than POST, so a document is never submitted twice.
/// </summary>
/// <param name="client">The HTTP client.</param>
/// <param name="options">The options.</param>
public sealed class HttpOpenApiInvoiceTransport(HttpClient client, IOptions<OpenApiInvoiceOptions> options) : IOpenApiInvoiceTransport
{
    private const int MaxRetryAfterSeconds = 30;

    /// <inheritdoc/>
    public Task<OaiGatewayReply> SendAsync(OaiGatewayTarget target, OaiGatewayRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(request);
        return SendCoreAsync(target, request, cancellationToken);
    }

    private static bool Retries(string method, int status) =>
        status == (int)HttpStatusCode.TooManyRequests
        || (!string.Equals(method, "POST", StringComparison.Ordinal) && (status == 0 || status >= 500));

    private static JsonObject? Decode(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        try
        {
            return JsonNode.Parse(text) as JsonObject;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private async Task<OaiGatewayReply> SendCoreAsync(OaiGatewayTarget target, OaiGatewayRequest request, CancellationToken cancellationToken)
    {
        var started = Stopwatch.GetTimestamp();
        var limit = Math.Max(1, options.Value.HttpRetries);
        var attempt = 0;
        while (true)
        {
            attempt++;
            var (status, body, content, retryAfter) = await AttemptAsync(target, request, cancellationToken).ConfigureAwait(false);
            if (attempt >= limit || !Retries(request.Method, status))
            {
                return new OaiGatewayReply(status, body, attempt, (int)Stopwatch.GetElapsedTime(started).TotalMilliseconds) { Content = content };
            }

            var wait = retryAfter ?? TimeSpan.FromMilliseconds(Math.Max(0, options.Value.RetryBaseMilliseconds) * Math.Pow(2, attempt - 1));
            await Task.Delay(wait, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<(int Status, JsonObject? Body, ReadOnlyMemory<byte> Content, TimeSpan? RetryAfter)> AttemptAsync(OaiGatewayTarget target, OaiGatewayRequest request, CancellationToken cancellationToken)
    {
        using var message = new HttpRequestMessage(new HttpMethod(request.Method), new Uri(options.Value.HostFor(target.Environment) + request.Path, UriKind.Absolute));
        message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", target.Token);
        message.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue(request.Accept ?? "application/json"));
        if (request.Accept is { } accept)
        {
            // The service selects the representation of a file by the content type of the request.
            message.Content = new ByteArrayContent([]);
            message.Content.Headers.ContentType = new MediaTypeHeaderValue(accept);
        }
        else if (request.Xml is { } xml)
        {
            message.Content = new StringContent(xml, Encoding.UTF8, "application/xml");
        }
        else if (request.Body is { } payload)
        {
            message.Content = new StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json");
        }

        foreach (var (name, value) in request.Headers ?? new Dictionary<string, string>(StringComparer.Ordinal))
        {
            // A value with line breaks is refused by the client: it cannot inject a header.
            _ = message.Headers.TryAddWithoutValidation(name, value);
        }

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(Math.Max(1, target.TimeoutSeconds)));
        try
        {
            using var response = await client.SendAsync(message, timeout.Token).ConfigureAwait(false);
            var bytes = request.Accept is not null && response.IsSuccessStatusCode
                ? await response.Content.ReadAsByteArrayAsync(timeout.Token).ConfigureAwait(false)
                : [];
            var text = bytes.Length > 0 ? string.Empty : await response.Content.ReadAsStringAsync(timeout.Token).ConfigureAwait(false);
            var after = response.Headers.RetryAfter?.Delta;
            TimeSpan? wait = after is { TotalSeconds: > 0 } delta
                ? TimeSpan.FromSeconds(Math.Min(delta.TotalSeconds, MaxRetryAfterSeconds))
                : null;
            return ((int)response.StatusCode, Decode(text), bytes, wait);
        }
        catch (HttpRequestException)
        {
            return (0, null, default, null);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return (0, null, default, null);
        }
    }
}
