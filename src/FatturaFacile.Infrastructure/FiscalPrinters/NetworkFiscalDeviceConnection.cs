// <copyright file="NetworkFiscalDeviceConnection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Buffers;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.FiscalPrinters;
using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Infrastructure.Iam.Sso;

namespace FatturaFacile.Infrastructure.FiscalPrinters;

/// <summary>
/// HTTP for the Epson service and the AdE cloud, TCP for the other printers. Every connection resolves the host, checks all its addresses
/// and connects to a checked address (no DNS rebinding, redirects or proxy). Printers may be on the LAN; the cloud must be public.
/// </summary>
public sealed class NetworkFiscalDeviceConnection : IFiscalDeviceConnection
{
    private const int MaxResponseBytes = 262144;
    private const int DefaultPrinterPort = 9100;
    private static readonly string[] AnswerEnds = [$"{RchProtocolBuilder.Xoff}", "</response>", "</CustomResponse>", "</RchResponse>", "</CardServiceResponse>"];

    /// <inheritdoc/>
    public Task<string> ExchangeAsync(FiscalDeviceEndpoint endpoint, string operation, string payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        ArgumentNullException.ThrowIfNull(payload);
        if (string.Equals(operation, "transmit", StringComparison.Ordinal))
        {
            // The closure goes to the AdE cloud channel whatever prints the receipts.
            return CloudAsync(endpoint, operation, payload, cancellationToken);
        }

        return endpoint.Protocol switch
        {
            FiscalDriverProtocols.EpsonFiscalXml => EpsonAsync(endpoint, payload, cancellationToken),
            FiscalDriverProtocols.AdeCloud => CloudAsync(endpoint, operation, payload, cancellationToken),
            FiscalDriverProtocols.SwissEscPos => SocketExchangeAsync(endpoint, Convert.FromBase64String(payload), expectAnswer: false, cancellationToken),
            _ => SocketExchangeAsync(endpoint, Encoding.UTF8.GetBytes(payload), expectAnswer: true, cancellationToken),
        };
    }

    /// <inheritdoc/>
    public Task<string> RequestAsync(FiscalCloudRequest request, int timeoutMs, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return string.Equals(request.Url.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal)
            ? CallProviderAsync(request, timeoutMs, cancellationToken)
            : throw new FiscalDeviceUnreachableException("The payment provider address is not valid.");
    }

    /// <inheritdoc/>
    public Task ProbeAsync(FiscalDeviceEndpoint endpoint, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        return string.Equals(endpoint.Protocol, FiscalDriverProtocols.AdeCloud, StringComparison.Ordinal)
            ? CloudTokenAsync(endpoint, cancellationToken)
            : ProbeSocketAsync(endpoint, cancellationToken);
    }

    private static bool IsTransportFailure(Exception exception) =>
        exception is HttpRequestException or FiscalDeviceUnreachableException || IsSocketFailure(exception);

    private static bool IsSocketFailure(Exception exception) => exception is SocketException or IOException or OperationCanceledException;

    private static TimeSpan Timeout(FiscalDeviceEndpoint endpoint) => TimeSpan.FromMilliseconds(Math.Clamp(endpoint.TimeoutMs, 500, 60000));

    private static async Task<Socket> ConnectAsync(string? host, int port, Func<IPAddress, bool> isAllowed, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(host))
        {
            throw new FiscalDeviceUnreachableException("The device has no network address.");
        }

        var addresses = IPAddress.TryParse(host, out var literal) ? [literal] : await Dns.GetHostAddressesAsync(host, cancellationToken).ConfigureAwait(false);
        if (addresses.Length == 0 || !addresses.All(isAllowed))
        {
            throw new FiscalDeviceUnreachableException("The network address is not allowed.");
        }

        var socket = new Socket(addresses[0].AddressFamily, SocketType.Stream, ProtocolType.Tcp);
        try
        {
            await socket.ConnectAsync(addresses[0], port, cancellationToken).ConfigureAwait(false);
            return socket;
        }
        catch
        {
            socket.Dispose();
            throw;
        }
    }

    private static int PrinterPort(FiscalDeviceEndpoint endpoint) => endpoint.Port ?? DefaultPrinterPort;

    private static async Task ProbeSocketAsync(FiscalDeviceEndpoint endpoint, CancellationToken cancellationToken)
    {
        var port = string.Equals(endpoint.Protocol, FiscalDriverProtocols.EpsonFiscalXml, StringComparison.Ordinal) ? endpoint.Port ?? 80 : PrinterPort(endpoint);
        using var budget = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        budget.CancelAfter(Timeout(endpoint));
        try
        {
            using var socket = await ConnectAsync(endpoint.Host, port, FiscalNetworkTarget.IsAllowed, budget.Token).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is SocketException or OperationCanceledException && !cancellationToken.IsCancellationRequested)
        {
            throw new FiscalDeviceUnreachableException("The device did not answer within the timeout.", exception);
        }
    }

    private static async Task<string> SocketExchangeAsync(FiscalDeviceEndpoint endpoint, byte[] payload, bool expectAnswer, CancellationToken cancellationToken)
    {
        using var budget = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        budget.CancelAfter(Timeout(endpoint));
        var reached = false;
        try
        {
            using var socket = await ConnectAsync(endpoint.Host, PrinterPort(endpoint), FiscalNetworkTarget.IsAllowed, budget.Token).ConfigureAwait(false);
            var stream = new NetworkStream(socket, ownsSocket: false);
            await using (stream.ConfigureAwait(false))
            {
                reached = true;
                await stream.WriteAsync(payload, budget.Token).ConfigureAwait(false);
                await stream.FlushAsync(budget.Token).ConfigureAwait(false);
                return expectAnswer ? await ReadAnswerAsync(stream, budget.Token).ConfigureAwait(false) : string.Empty;
            }
        }
        catch (Exception exception) when (exception is SocketException or IOException or OperationCanceledException && !cancellationToken.IsCancellationRequested)
        {
            throw new FiscalDeviceUnreachableException("The device did not answer within the timeout.", exception) { MayHaveReached = reached };
        }
    }

    private static async Task<string> ReadAnswerAsync(NetworkStream stream, CancellationToken cancellationToken)
    {
        var answer = new ArrayBufferWriter<byte>();
        var buffer = new byte[4096];
        while (answer.WrittenCount < MaxResponseBytes)
        {
            var count = await stream.ReadAsync(buffer, cancellationToken).ConfigureAwait(false);
            if (count == 0)
            {
                break;
            }

            answer.Write(buffer.AsSpan(0, count));
            var text = Encoding.UTF8.GetString(answer.WrittenSpan);
            if (AnswerEnds.Any(end => text.Contains(end, StringComparison.Ordinal)))
            {
                break;
            }
        }

        return answer.WrittenCount > 0
            ? Encoding.UTF8.GetString(answer.WrittenSpan)
            : throw new FiscalDeviceUnreachableException("The device closed the connection without an answer.") { MayHaveReached = true };
    }

    private static async Task<string> SendAsync(FiscalDeviceEndpoint endpoint, HttpRequestMessage request, Func<IPAddress, bool> isAllowed, CancellationToken cancellationToken)
    {
        var reached = false;
        using var handler = new SocketsHttpHandler
        {
            AllowAutoRedirect = false,
            UseProxy = false,
            ConnectCallback = async (context, token) =>
            {
#pragma warning disable IDISP004 // The stream owns the socket.
                var stream = new NetworkStream(await ConnectAsync(context.DnsEndPoint.Host, context.DnsEndPoint.Port, isAllowed, token).ConfigureAwait(false), ownsSocket: true);
#pragma warning restore IDISP004
                reached = true;
                return stream;
            },
        };
        using var invoker = new HttpMessageInvoker(handler, disposeHandler: false);
        using var budget = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        budget.CancelAfter(Timeout(endpoint));
        try
        {
            using var response = await invoker.SendAsync(request, budget.Token).ConfigureAwait(false);
            _ = response.EnsureSuccessStatusCode();
            await response.Content.LoadIntoBufferAsync(MaxResponseBytes, budget.Token).ConfigureAwait(false);
            return await response.Content.ReadAsStringAsync(budget.Token).ConfigureAwait(false);
        }
        catch (Exception exception) when (IsTransportFailure(exception) && !cancellationToken.IsCancellationRequested)
        {
            throw new FiscalDeviceUnreachableException("The service did not answer successfully.", exception) { MayHaveReached = reached };
        }
    }

    private static async Task<string> EpsonAsync(FiscalDeviceEndpoint endpoint, string payload, CancellationToken cancellationToken)
    {
        var host = endpoint.Host ?? string.Empty;
        if (!FiscalNetworkTarget.IsAllowedHost(host))
        {
            throw new FiscalDeviceUnreachableException("The network address is not allowed.");
        }

        var port = endpoint.Port ?? 80;
        var builder = new UriBuilder(port == 443 ? Uri.UriSchemeHttps : Uri.UriSchemeHttp, host, port, EpsonFiscalXmlBuilder.Endpoint)
        {
            Query = string.Create(System.Globalization.CultureInfo.InvariantCulture, $"devid=local_printer&timeout={endpoint.TimeoutMs}"),
        };
        using var request = new HttpRequestMessage(HttpMethod.Post, builder.Uri) { Content = new StringContent(payload, Encoding.UTF8, "text/xml") };
        return await SendAsync(endpoint, request, FiscalNetworkTarget.IsAllowed, cancellationToken).ConfigureAwait(false);
    }

    private static async Task<string> CallProviderAsync(FiscalCloudRequest call, int timeoutMs, CancellationToken cancellationToken)
    {
        var method = call.IsPost || call.Form is not null || call.Json is not null ? HttpMethod.Post : HttpMethod.Get;
        using var request = new HttpRequestMessage(method, call.Url);
        if (call.Form is not null)
        {
            request.Content = new FormUrlEncodedContent(call.Form);
        }
        else if (call.Json is not null)
        {
            request.Content = new StringContent(call.Json, Encoding.UTF8, "application/json");
        }

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", call.BearerToken);
        var endpoint = new FiscalDeviceEndpoint("Cloud", call.Url.Host, call.Url.Port, timeoutMs, new Dictionary<string, string>(StringComparer.Ordinal));
        return await SendAsync(endpoint, request, OutboundAddressGuard.IsPublic, cancellationToken).ConfigureAwait(false);
    }

    private static Uri CloudUri(FiscalDeviceEndpoint endpoint, string path) =>
        endpoint.Settings.TryGetValue("ade_base_url", out var url) && Uri.TryCreate(url.TrimEnd('/') + path, UriKind.Absolute, out var uri) && string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal)
            ? uri
            : throw new FiscalDeviceUnreachableException("The AdE cloud service has no valid base URL configured.");

    private static async Task<string> CloudTokenAsync(FiscalDeviceEndpoint endpoint, CancellationToken cancellationToken)
    {
        if (!endpoint.Settings.TryGetValue("ade_client_id", out var id) || !endpoint.Settings.TryGetValue("ade_client_secret", out var secret))
        {
            throw new FiscalDeviceUnreachableException("The AdE cloud credentials are not configured.");
        }

        using var request = new HttpRequestMessage(HttpMethod.Post, CloudUri(endpoint, "/oauth/token"))
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string>(StringComparer.Ordinal) { ["grant_type"] = "client_credentials", ["client_id"] = id, ["client_secret"] = secret }),
        };
        try
        {
            using var document = JsonDocument.Parse(await SendAsync(endpoint, request, OutboundAddressGuard.IsPublic, cancellationToken).ConfigureAwait(false));
            return document.RootElement.TryGetProperty("access_token", out var token) && token.GetString() is { Length: > 0 } value
                ? value
                : throw new FiscalDeviceUnreachableException("The AdE cloud service returned no token.");
        }
        catch (Exception exception) when (exception is JsonException or InvalidOperationException or FiscalDeviceUnreachableException)
        {
            // Nothing was printed: only the sign-in failed.
            throw new FiscalDeviceUnreachableException("The AdE cloud sign-in failed.", exception);
        }
    }

    private static async Task<string> CloudAsync(FiscalDeviceEndpoint endpoint, string operation, string payload, CancellationToken cancellationToken)
    {
        var path = operation switch
        {
            "receipt" => "/documenti-commerciali",
            "closure" => "/chiusure",
            "transmit" => "/corrispettivi",
            _ => "/stato",
        };
        var token = await CloudTokenAsync(endpoint, cancellationToken).ConfigureAwait(false);
        using var request = new HttpRequestMessage(HttpMethod.Post, CloudUri(endpoint, path)) { Content = new StringContent(payload, Encoding.UTF8, "application/json") };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return await SendAsync(endpoint, request, OutboundAddressGuard.IsPublic, cancellationToken).ConfigureAwait(false);
    }
}
