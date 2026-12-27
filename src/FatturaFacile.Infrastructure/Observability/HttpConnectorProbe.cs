// <copyright file="HttpConnectorProbe.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics;
using System.Globalization;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using FatturaFacile.Application.Observability;
using FatturaFacile.Domain.Siem;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.Observability;

/// <summary>Probes a connector over HTTPS without following redirects and reads the remaining life of its certificate.</summary>
/// <param name="clients">The HTTP clients.</param>
/// <param name="options">The settings.</param>
public sealed class HttpConnectorProbe(IHttpClientFactory clients, IOptions<ObservabilityOptions> options) : IConnectorProbe
{
    /// <summary>The name of the HTTP client.</summary>
    public const string ClientName = "observability-probe";

    /// <inheritdoc/>
    public Task<ProbeResult> ProbeAsync(ConnectorDefinition connector, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(connector);
        return ProbeCoreAsync(connector, cancellationToken);
    }

    private static bool IsHandshakeFailure(Exception exception) => exception switch
    {
        SocketException or IOException or AuthenticationException => true,
        OperationCanceledException or FormatException => true,
        _ => false,
    };

    private static bool IsUnanswered(Exception exception, CancellationToken caller) => exception switch
    {
        HttpRequestException or UriFormatException => true,
        OperationCanceledException => !caller.IsCancellationRequested,
        _ => false,
    };

    private static string Describe(Exception exception)
    {
        var text = TelemetryRedactor.Redact(exception.Message.ReplaceLineEndings(" "));
        return text[..Math.Min(text.Length, 240)];
    }

    private static async Task<int?> CertificateDaysAsync(Uri address, CancellationToken cancellationToken)
    {
        try
        {
            using var socket = new TcpClient();
            await socket.ConnectAsync(address.Host, address.Port, cancellationToken).ConfigureAwait(false);
            var network = socket.GetStream();
            await using var owned = network.ConfigureAwait(false);
            var stream = new SslStream(network, leaveInnerStreamOpen: true);
            await using (stream.ConfigureAwait(false))
            {
                await stream.AuthenticateAsClientAsync(new SslClientAuthenticationOptions { TargetHost = address.Host }, cancellationToken).ConfigureAwait(false);
                return stream.RemoteCertificate is { } certificate
                    ? (int)Math.Floor((DateTime.Parse(certificate.GetExpirationDateString(), CultureInfo.CurrentCulture) - DateTime.Now).TotalDays)
                    : null;
            }
        }
        catch (Exception exception) when (IsHandshakeFailure(exception))
        {
            return null;
        }
    }

    private async Task<ProbeResult> ProbeCoreAsync(ConnectorDefinition connector, CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(Math.Max(1, options.Value.ProbeTimeoutSeconds)));
        var watch = Stopwatch.StartNew();
        try
        {
            var address = new Uri(connector.Url);
            using var client = clients.CreateClient(ClientName);
            using var response = await client.GetAsync(address, HttpCompletionOption.ResponseHeadersRead, timeout.Token).ConfigureAwait(false);
            var latency = (int)watch.ElapsedMilliseconds;
            var status = (int)response.StatusCode;
            var ok = connector.Expected.Contains(status);
            var days = string.Equals(address.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal)
                ? await CertificateDaysAsync(address, timeout.Token).ConfigureAwait(false)
                : null;
            var error = ok ? null : "HTTP " + status.ToString(CultureInfo.InvariantCulture);
            return new ProbeResult(ok, status, latency, days, days is null or >= 0, error);
        }
        catch (Exception exception) when (IsUnanswered(exception, cancellationToken))
        {
            var tls = exception.InnerException is AuthenticationException ? false : (bool?)null;
            return new ProbeResult(Ok: false, HttpStatus: null, (int)watch.ElapsedMilliseconds, TlsDaysRemaining: null, tls, Describe(exception));
        }
    }
}
