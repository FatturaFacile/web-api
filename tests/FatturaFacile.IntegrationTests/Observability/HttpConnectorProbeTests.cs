// <copyright file="HttpConnectorProbeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDISP014 // Test doubles: the factory wraps a scripted handler for each client it hands out.

using System.Globalization;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using FatturaFacile.Application.Observability;
using FatturaFacile.Infrastructure.Observability;
using FatturaFacile.IntegrationTests.ElectronicSignature;
using FatturaFacile.IntegrationTests.Networking;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.Observability;

/// <summary>The connector probe: the answer comes from a scripted handler, the certificate check reaches a loopback server.</summary>
public sealed class HttpConnectorProbeTests
{
    [Theory]
    [InlineData(HttpStatusCode.OK, true, null)]
    [InlineData(HttpStatusCode.ServiceUnavailable, false, "HTTP 503")]
    public async Task Probe_ComparesTheStatusWithTheExpectedOnes(HttpStatusCode status, bool ok, string? error)
    {
        var probe = Probe(Answering(status));

        var result = await probe.ProbeAsync(Connector("http://connector.example.test/"), default);

        Assert.Equal((ok, (int?)status, error), (result.Ok, result.HttpStatus, result.Error));
        Assert.Null(result.TlsDaysRemaining);
        Assert.True(result.TlsValid);
        Assert.True(result.LatencyMs >= 0);
    }

    [Theory]
    [InlineData("closes")]
    [InlineData("untrusted")]
    [InlineData("silent")]
    public async Task Probe_ACertificateThatCannotBeReadLeavesTheDaysUnknown(string behaviour)
    {
        using var certificate = SignatureSamples.SelfSigned("127.0.0.1");
        await using var server = ScriptedServer.Start(IPAddress.Loopback, async (stream, token) =>
        {
            if (string.Equals(behaviour, "silent", StringComparison.Ordinal))
            {
                await stream.CopyToAsync(Stream.Null, token);
            }
            else if (string.Equals(behaviour, "untrusted", StringComparison.Ordinal))
            {
                await using var tls = new SslStream(stream, leaveInnerStreamOpen: true);
                try
                {
                    await tls.AuthenticateAsServerAsync(new SslServerAuthenticationOptions { ServerCertificate = certificate }, token);
                }
                catch (AuthenticationException)
                {
                    // The client refuses the certificate.
                }
            }
        });

        var result = await Probe(Answering(HttpStatusCode.OK), timeoutSeconds: 1).ProbeAsync(Connector(Address(server.Port)), default);

        Assert.True(result.Ok);
        Assert.Null(result.TlsDaysRemaining);
        Assert.True(result.TlsValid);
    }

    [Fact]
    public async Task Probe_ARefusedCertificateConnectionLeavesTheDaysUnknown()
    {
        var port = ScriptedServer.UnusedPort(IPAddress.Loopback);

        var result = await Probe(Answering(HttpStatusCode.OK)).ProbeAsync(Connector(Address(port)), default);

        Assert.True(result.Ok);
        Assert.Null(result.TlsDaysRemaining);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Probe_ATransportFailureTellsWhetherTlsFailed(bool tlsFailure)
    {
        var inner = tlsFailure ? (Exception)new AuthenticationException("bad certificate") : new SocketException();
        var probe = Probe(new AsyncHandler((_, _) => throw new HttpRequestException("failed", inner)));

        var result = await probe.ProbeAsync(Connector("https://connector.example.test/"), default);

        Assert.Equal((false, null, "failed"), (result.Ok, result.HttpStatus, result.Error));
        Assert.Equal(tlsFailure ? false : null, result.TlsValid);
    }

    [Fact]
    public async Task Probe_TheErrorIsRedactedOnOneLineAndCut()
    {
        var probe = Probe(new AsyncHandler((_, _) => throw new HttpRequestException("password=hunter2\n" + new string('x', 500))));

        var result = await probe.ProbeAsync(Connector("https://connector.example.test/"), default);

        Assert.Equal(240, result.Error!.Length);
        Assert.StartsWith("password=[REDACTED] x", result.Error, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Probe_ASilentConnectorTimesOut()
    {
        var result = await Probe(AsyncHandler.Silent(), timeoutSeconds: 0).ProbeAsync(Connector("https://connector.example.test/"), default);

        Assert.False(result.Ok);
        Assert.Null(result.HttpStatus);
        Assert.Null(result.TlsValid);
        Assert.NotNull(result.Error);
    }

    [Fact]
    public async Task Probe_AnInvalidAddressIsReported()
    {
        var result = await Probe(Answering(HttpStatusCode.OK)).ProbeAsync(Connector("not an address"), default);

        Assert.False(result.Ok);
        Assert.NotNull(result.Error);
    }

    [Fact]
    public async Task Probe_ACancelledCallStaysCancelled()
    {
        using var cancelled = new CancellationTokenSource();
        await cancelled.CancelAsync();

        _ = await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            Probe(AsyncHandler.Silent()).ProbeAsync(Connector("https://connector.example.test/"), cancelled.Token));
    }

    [Fact]
    public async Task Probe_AnUnexpectedFailureIsNotHidden()
    {
        var probe = Probe(new AsyncHandler((_, _) => throw new InvalidOperationException("bug")));

        _ = await Assert.ThrowsAsync<InvalidOperationException>(() => probe.ProbeAsync(Connector("https://connector.example.test/"), default));
    }

    private static string Address(int port) => string.Create(CultureInfo.InvariantCulture, $"https://127.0.0.1:{port}/");

    private static ConnectorDefinition Connector(string url) => new("key", "CH", "group", url, [200]);

    private static AsyncHandler Answering(HttpStatusCode status) => new((_, _) => Task.FromResult(new HttpResponseMessage(status)));

    private static HttpConnectorProbe Probe(HttpMessageHandler handler, int timeoutSeconds = 8)
    {
        var clients = new Mock<IHttpClientFactory>();
        clients.Setup(c => c.CreateClient(HttpConnectorProbe.ClientName)).Returns(() => new HttpClient(handler, disposeHandler: false));
        return new HttpConnectorProbe(clients.Object, Options.Create(new ObservabilityOptions { ProbeTimeoutSeconds = timeoutSeconds }));
    }
}
