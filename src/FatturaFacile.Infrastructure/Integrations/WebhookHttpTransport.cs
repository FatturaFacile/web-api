// <copyright file="WebhookHttpTransport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Text;
using FatturaFacile.Application.Integrations.Webhooks;

namespace FatturaFacile.Infrastructure.Integrations;

/// <summary>
/// <see cref="IWebhookTransport"/> over HTTPS. The host is resolved once per connection, every address must be public and
/// the socket connects to the checked address (no DNS rebinding). No redirects, proxy, cookies or trace headers, and no
/// request or response is logged. There is deliberately no switch to allow private networks.
/// </summary>
public sealed class WebhookHttpTransport : IWebhookTransport, IDisposable
{
    private const int ExcerptBytes = 1024;

    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    private readonly HttpMessageInvoker _invoker;

    /// <summary>Initializes a new instance of the <see cref="WebhookHttpTransport"/> class.</summary>
    [SuppressMessage("Reliability", "CA2000:Dispose objects before losing scope", Justification = "The invoker owns and disposes the handler.")]
    [SuppressMessage("IDisposableAnalyzers.Correctness", "IDISP001:Dispose created", Justification = "The invoker owns and disposes the handler.")]
    [SuppressMessage("IDisposableAnalyzers.Correctness", "IDISP004:Don't ignore created IDisposable", Justification = "The invoker owns and disposes the handler.")]
    public WebhookHttpTransport()
    {
        _invoker = new HttpMessageInvoker(
            new SocketsHttpHandler
            {
                AllowAutoRedirect = false,
                UseProxy = false,
                UseCookies = false,
                ActivityHeadersPropagator = null,
                ConnectTimeout = TimeSpan.FromSeconds(5),
                PooledConnectionLifetime = TimeSpan.FromMinutes(1),
                ConnectCallback = (context, cancellationToken) => ConnectAsync(context.DnsEndPoint, cancellationToken),
            },
            disposeHandler: true);
    }

    /// <inheritdoc/>
    public async Task<bool> IsPublicHostAsync(string host, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(host))
        {
            return false;
        }

        try
        {
            var addresses = await Dns.GetHostAddressesAsync(host, cancellationToken).ConfigureAwait(false);
            return addresses.Length > 0 && Array.TrueForAll(addresses, WebhookAddressRules.IsAllowed);
        }
        catch (Exception exception) when (exception is SocketException or ArgumentException)
        {
            return false;
        }
    }

    /// <inheritdoc/>
    public Task<WebhookResponse> PostAsync(Uri url, string body, IReadOnlyDictionary<string, string> headers, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(url);
        ArgumentNullException.ThrowIfNull(body);
        ArgumentNullException.ThrowIfNull(headers);
        return PostCoreAsync(url, body, headers, cancellationToken);
    }

    /// <inheritdoc/>
    public void Dispose() => _invoker.Dispose();

    [SuppressMessage("Reliability", "CA2000:Dispose objects before losing scope", Justification = "The socket is disposed on failure and otherwise owned by the returned stream.")]
    [SuppressMessage("IDisposableAnalyzers.Correctness", "IDISP001:Dispose created", Justification = "The socket is disposed on failure and otherwise owned by the returned stream.")]
    private static async ValueTask<Stream> ConnectAsync(DnsEndPoint endpoint, CancellationToken cancellationToken)
    {
        var addresses = await Dns.GetHostAddressesAsync(endpoint.Host, cancellationToken).ConfigureAwait(false);
        if (addresses.Length == 0 || !Array.TrueForAll(addresses, WebhookAddressRules.IsAllowed))
        {
            throw new WebhookBlockedAddressException();
        }

        var socket = new Socket(SocketType.Stream, ProtocolType.Tcp) { NoDelay = true };
        try
        {
            await socket.ConnectAsync(addresses, endpoint.Port, cancellationToken).ConfigureAwait(false);
            return new NetworkStream(socket, ownsSocket: true);
        }
        catch
        {
            socket.Dispose();
            throw;
        }
    }

    private static async Task<string?> ReadExcerptAsync(HttpContent content, CancellationToken cancellationToken)
    {
        var stream = await content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        await using (stream.ConfigureAwait(false))
        {
            var buffer = new byte[ExcerptBytes];
            var read = await stream.ReadAtLeastAsync(buffer, buffer.Length, throwOnEndOfStream: false, cancellationToken).ConfigureAwait(false);
            var text = Encoding.UTF8.GetString(buffer, 0, read).Replace("\0", string.Empty, StringComparison.Ordinal);
            return text.Length == 0 ? null : text;
        }
    }

    private static int Elapsed(long started) => (int)Stopwatch.GetElapsedTime(started).TotalMilliseconds;

    private static string Reason(Exception exception)
    {
        for (var current = exception; current is not null; current = current.InnerException)
        {
            var reason = current switch
            {
                WebhookBlockedAddressException => "Blocked: the host does not resolve to public addresses only.",
                AuthenticationException => "The TLS certificate of the endpoint was not accepted.",
                SocketException => "The endpoint could not be reached.",
                _ => null,
            };
            if (reason is not null)
            {
                return reason;
            }
        }

        return exception is OperationCanceledException ? "The endpoint did not answer in time." : "The request failed.";
    }

    private async Task<WebhookResponse> PostCoreAsync(Uri url, string body, IReadOnlyDictionary<string, string> headers, CancellationToken cancellationToken)
    {
        var started = Stopwatch.GetTimestamp();
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        limit.CancelAfter(Timeout);
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Content = new StringContent(body, Encoding.UTF8, "application/json");
            foreach (var (name, value) in headers)
            {
                _ = request.Headers.TryAddWithoutValidation(name, value);
            }

            using var response = await _invoker.SendAsync(request, limit.Token).ConfigureAwait(false);
            var excerpt = await ReadExcerptAsync(response.Content, limit.Token).ConfigureAwait(false);
            return new WebhookResponse((int)response.StatusCode, excerpt, Error: null, Elapsed(started));
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested
            && exception is HttpRequestException or IOException or OperationCanceledException or WebhookBlockedAddressException)
        {
            return new WebhookResponse(StatusCode: null, Excerpt: null, Reason(exception), Elapsed(started));
        }
    }
}
