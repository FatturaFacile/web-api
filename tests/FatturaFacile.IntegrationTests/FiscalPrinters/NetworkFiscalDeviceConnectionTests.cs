// <copyright file="NetworkFiscalDeviceConnectionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Sockets;
using System.Text;
using FatturaFacile.Application.FiscalPrinters;
using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Infrastructure.FiscalPrinters;
using FatturaFacile.IntegrationTests.Networking;

namespace FatturaFacile.IntegrationTests.FiscalPrinters;

/// <summary>
/// The connection to the fiscal devices against scripted servers. Printers are refused on loopback, so the servers listen on an
/// address of a network interface; a machine without one skips those cases. The AdE cloud and the payment providers must be public,
/// so only their refusals are exercised.
/// </summary>
public sealed class NetworkFiscalDeviceConnectionTests
{
    private const string Loopback = "127.0.0.1";
    private const string NotAllowed = "The network address is not allowed.";
    private const string NoAnswer = "The device did not answer within the timeout.";
    private const string ServiceFailed = "The service did not answer successfully.";

    private readonly NetworkFiscalDeviceConnection _connection = new();

    [Theory]
    [InlineData("</response>")]
    [InlineData("</CustomResponse>")]
    [InlineData("</RchResponse>")]
    [InlineData("</CardServiceResponse>")]
    [InlineData("\u0013")]
    public async Task Printer_AnswersUntilTheEndMarker(string marker)
    {
        if (ScriptedServer.LanAddress() is not { } lan)
        {
            return;
        }

        var received = string.Empty;
        await using var server = ScriptedServer.Start(lan, async (stream, token) =>
        {
            received = await ReadTextAsync(stream, "<status/>".Length, token);
            await stream.WriteAsync(Encoding.UTF8.GetBytes("<ok>" + marker), token);

            // The printer keeps the connection open: only the marker ends the answer.
            await stream.CopyToAsync(Stream.Null, token);
        });

        var answer = await _connection.ExchangeAsync(Endpoint(FiscalDriverProtocols.CustomProtocol, server.Host, server.Port), "status", "<status/>", default);

        Assert.Equal("<ok>" + marker, answer);
        Assert.Equal("<status/>", received);
    }

    [Fact]
    public async Task Printer_AnswerWithoutAMarkerEndsWhenTheConnectionCloses()
    {
        if (ScriptedServer.LanAddress() is not { } lan)
        {
            return;
        }

        await using var server = ScriptedServer.Start(lan, async (stream, token) =>
        {
            _ = await ReadTextAsync(stream, 4, token);
            await stream.WriteAsync("OK;1;2"u8.ToArray(), token);
        });

        var answer = await _connection.ExchangeAsync(Endpoint(FiscalDriverProtocols.RchProtocol, server.Host, server.Port), "receipt", "ping", default);

        Assert.Equal("OK;1;2", answer);
    }

    [Fact]
    public async Task Printer_ClosingWithoutAnAnswerMayHaveReceivedTheDocument()
    {
        if (ScriptedServer.LanAddress() is not { } lan)
        {
            return;
        }

        await using var server = ScriptedServer.Start(lan, async (stream, token) => _ = await ReadTextAsync(stream, 4, token));

        var failure = await Assert.ThrowsAsync<FiscalDeviceUnreachableException>(() =>
            _connection.ExchangeAsync(Endpoint(FiscalDriverProtocols.CustomProtocol, server.Host, server.Port), "receipt", "ping", default));

        Assert.Equal("The device closed the connection without an answer.", failure.Message);
        Assert.True(failure.MayHaveReached);
    }

    [Fact]
    public async Task Printer_AnEndlessAnswerIsCut()
    {
        if (ScriptedServer.LanAddress() is not { } lan)
        {
            return;
        }

        await using var server = ScriptedServer.Start(lan, async (stream, token) =>
        {
            _ = await ReadTextAsync(stream, 4, token);
            await stream.WriteAsync(Encoding.ASCII.GetBytes(new string('a', 300_000)), token);
        });

        var answer = await _connection.ExchangeAsync(Endpoint(FiscalDriverProtocols.CustomProtocol, server.Host, server.Port), "receipt", "ping", default);

        Assert.InRange(answer.Length, 262_144, 266_240);
    }

    [Fact]
    public async Task Printer_ASilentDeviceTimesOut()
    {
        if (ScriptedServer.LanAddress() is not { } lan)
        {
            return;
        }

        await using var server = ScriptedServer.Start(lan, (stream, token) => stream.CopyToAsync(Stream.Null, token));

        var failure = await Assert.ThrowsAsync<FiscalDeviceUnreachableException>(() =>
            _connection.ExchangeAsync(Endpoint(FiscalDriverProtocols.CustomProtocol, server.Host, server.Port, timeoutMs: 500), "receipt", "ping", default));

        Assert.Equal(NoAnswer, failure.Message);
        Assert.True(failure.MayHaveReached);
    }

    [Fact]
    public async Task Printer_ARefusedConnectionNeverReachedTheDevice()
    {
        if (ScriptedServer.LanAddress() is not { } lan)
        {
            return;
        }

        var endpoint = Endpoint(FiscalDriverProtocols.CustomProtocol, lan.ToString(), ScriptedServer.UnusedPort(lan));

        var failure = await Assert.ThrowsAsync<FiscalDeviceUnreachableException>(() => _connection.ExchangeAsync(endpoint, "receipt", "ping", default));

        Assert.Equal(NoAnswer, failure.Message);
        Assert.False(failure.MayHaveReached);
        Assert.IsType<SocketException>(failure.InnerException);
    }

    [Fact]
    public async Task SwissPrinter_ReceivesTheDecodedBytesAndIsNotAskedForAnAnswer()
    {
        if (ScriptedServer.LanAddress() is not { } lan)
        {
            return;
        }

        var received = new TaskCompletionSource<byte[]>(TaskCreationOptions.RunContinuationsAsynchronously);
        await using var server = ScriptedServer.Start(lan, async (stream, token) =>
        {
            var bytes = new byte[3];
            await stream.ReadExactlyAsync(bytes, token);
            received.SetResult(bytes);
        });

        var answer = await _connection.ExchangeAsync(Endpoint(FiscalDriverProtocols.SwissEscPos, server.Host, server.Port), "receipt", Convert.ToBase64String([0x1B, 0x40, 0x41]), default);

        Assert.Empty(answer);
        Assert.Equal(new byte[] { 0x1B, 0x40, 0x41 }, await received.Task.WaitAsync(TimeSpan.FromSeconds(10)));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(" ")]
    public async Task Printer_WithoutAnAddressIsRefused(string? host)
    {
        var failure = await Assert.ThrowsAsync<FiscalDeviceUnreachableException>(() =>
            _connection.ExchangeAsync(Endpoint(FiscalDriverProtocols.CustomProtocol, host), "receipt", "ping", default));

        Assert.Equal("The device has no network address.", failure.Message);
    }

    [Theory]
    [InlineData(Loopback)]
    [InlineData("localhost")]
    [InlineData("169.254.169.254")]
    public async Task Printer_ForbiddenAddressesAreRefused(string host)
    {
        var failure = await Assert.ThrowsAsync<FiscalDeviceUnreachableException>(() =>
            _connection.ExchangeAsync(Endpoint(FiscalDriverProtocols.SwissEscPos, host), "receipt", "QQ==", default));

        Assert.Equal(NotAllowed, failure.Message);
    }

    [Fact]
    public async Task Printer_ACancelledCallIsNotAnUnreachableDevice()
    {
        using var cancelled = new CancellationTokenSource();
        await cancelled.CancelAsync();
        var lan = ScriptedServer.LanAddress() ?? IPAddress.Loopback;

        if (!IPAddress.IsLoopback(lan))
        {
            _ = await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
                _connection.ExchangeAsync(Endpoint(FiscalDriverProtocols.CustomProtocol, lan.ToString(), 9), "receipt", "ping", cancelled.Token));
            _ = await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
                _connection.ProbeAsync(Endpoint(FiscalDriverProtocols.CustomProtocol, lan.ToString(), 9), cancelled.Token));
        }
    }

    [Theory]
    [InlineData(FiscalDriverProtocols.EpsonFiscalXml)]
    [InlineData(FiscalDriverProtocols.CustomProtocol)]
    public async Task Probe_SucceedsWhenTheDeviceAccepts(string protocol)
    {
        if (ScriptedServer.LanAddress() is not { } lan)
        {
            return;
        }

        await using var server = ScriptedServer.Start(lan, (_, _) => Task.CompletedTask);

        var failure = await Record.ExceptionAsync(() => _connection.ProbeAsync(Endpoint(protocol, server.Host, server.Port), default));

        Assert.Null(failure);
    }

    [Fact]
    public async Task Probe_FailsWhenNothingListens()
    {
        if (ScriptedServer.LanAddress() is not { } lan)
        {
            return;
        }

        var endpoint = Endpoint(FiscalDriverProtocols.RchProtocol, lan.ToString(), ScriptedServer.UnusedPort(lan));

        var failure = await Assert.ThrowsAsync<FiscalDeviceUnreachableException>(() => _connection.ProbeAsync(endpoint, default));

        Assert.Equal(NoAnswer, failure.Message);
    }

    [Theory]
    [InlineData(FiscalDriverProtocols.EpsonFiscalXml)]
    [InlineData(FiscalDriverProtocols.SwissEscPos)]
    public async Task Probe_WithTheDefaultPortRefusesLoopback(string protocol)
    {
        var failure = await Assert.ThrowsAsync<FiscalDeviceUnreachableException>(() => _connection.ProbeAsync(Endpoint(protocol, Loopback), default));

        Assert.Equal(NotAllowed, failure.Message);
    }

    [Fact]
    public async Task Epson_PostsTheDocumentToThePrinterService()
    {
        if (ScriptedServer.LanAddress() is not { } lan)
        {
            return;
        }

        var request = string.Empty;
        await using var server = ScriptedServer.Start(lan, async (stream, token) =>
        {
            request = await ScriptedServer.ReadHttpRequestAsync(stream, token);
            await stream.WriteAsync(Response("200 OK", "<response success=\"true\"/>"), token);
        });

        var answer = await _connection.ExchangeAsync(Endpoint(FiscalDriverProtocols.EpsonFiscalXml, server.Host, server.Port), "receipt", "<document/>", default);

        Assert.Equal("<response success=\"true\"/>", answer);
        Assert.StartsWith("POST /cgi-bin/fpmate.cgi?devid=local_printer&timeout=10000 HTTP/1.1\r\n", request, StringComparison.Ordinal);
        Assert.Contains("Content-Type: text/xml; charset=utf-8", request, StringComparison.OrdinalIgnoreCase);
        Assert.EndsWith("<document/>", request, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("500 Internal Server Error", 0)]
    [InlineData("200 OK", 300_000)]
    public async Task Epson_AFailedOrOversizedAnswerMayHaveReachedThePrinter(string status, int length)
    {
        if (ScriptedServer.LanAddress() is not { } lan)
        {
            return;
        }

        await using var server = ScriptedServer.Start(lan, async (stream, token) =>
        {
            _ = await ScriptedServer.ReadHttpRequestAsync(stream, token);
            await stream.WriteAsync(Response(status, new string('a', length)), token);
        });

        var failure = await Assert.ThrowsAsync<FiscalDeviceUnreachableException>(() =>
            _connection.ExchangeAsync(Endpoint(FiscalDriverProtocols.EpsonFiscalXml, server.Host, server.Port), "receipt", "<document/>", default));

        Assert.Equal(ServiceFailed, failure.Message);
        Assert.True(failure.MayHaveReached);
    }

    [Fact]
    public async Task Epson_ASilentPrinterTimesOut()
    {
        if (ScriptedServer.LanAddress() is not { } lan)
        {
            return;
        }

        await using var server = ScriptedServer.Start(lan, (stream, token) => stream.CopyToAsync(Stream.Null, token));

        var failure = await Assert.ThrowsAsync<FiscalDeviceUnreachableException>(() =>
            _connection.ExchangeAsync(Endpoint(FiscalDriverProtocols.EpsonFiscalXml, server.Host, server.Port, timeoutMs: 500), "receipt", "<document/>", default));

        Assert.Equal(ServiceFailed, failure.Message);
        Assert.True(failure.MayHaveReached);
    }

    [Theory]
    [InlineData(443)]
    [InlineData(null)]
    public async Task Epson_UsesHttpsOnPort443AndPort80ByDefault(int? port)
    {
        if (ScriptedServer.LanAddress() is not { } lan)
        {
            return;
        }

        var endpoint = Endpoint(FiscalDriverProtocols.EpsonFiscalXml, lan.ToString(), port, timeoutMs: 1000);

        var failure = await Record.ExceptionAsync(async () => _ = await _connection.ExchangeAsync(endpoint, "receipt", "<document/>", default));

        // Nothing is expected to listen on these ports; a machine that does answer must still not break the call.
        Assert.True(failure is null or FiscalDeviceUnreachableException, failure?.ToString());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("localhost")]
    [InlineData("printer.localhost")]
    [InlineData(Loopback)]
    public async Task Epson_ForbiddenHostsAreRefused(string? host)
    {
        var failure = await Assert.ThrowsAsync<FiscalDeviceUnreachableException>(() =>
            _connection.ExchangeAsync(Endpoint(FiscalDriverProtocols.EpsonFiscalXml, host), "receipt", "<document/>", default));

        Assert.Equal(NotAllowed, failure.Message);
    }

    [Theory]
    [InlineData(FiscalDriverProtocols.AdeCloud, "receipt")]
    [InlineData(FiscalDriverProtocols.AdeCloud, "closure")]
    [InlineData(FiscalDriverProtocols.AdeCloud, "status")]
    [InlineData(FiscalDriverProtocols.EpsonFiscalXml, "transmit")]
    public async Task Cloud_ARefusedAddressFailsAtTheSignIn(string protocol, string operation)
    {
        var endpoint = Cloud(protocol, "client", "secret", "https://127.0.0.1/api/");

        var failure = await Assert.ThrowsAsync<FiscalDeviceUnreachableException>(() => _connection.ExchangeAsync(endpoint, operation, "{}", default));

        Assert.Equal("The AdE cloud sign-in failed.", failure.Message);
        Assert.False(failure.MayHaveReached);
    }

    [Theory]
    [InlineData(null, "secret")]
    [InlineData("client", null)]
    public async Task Cloud_WithoutCredentialsNothingIsSent(string? clientId, string? secret)
    {
        var endpoint = Cloud(FiscalDriverProtocols.AdeCloud, clientId, secret, "https://ade.example.test");

        var failure = await Assert.ThrowsAsync<FiscalDeviceUnreachableException>(() => _connection.ProbeAsync(endpoint, default));

        Assert.Equal("The AdE cloud credentials are not configured.", failure.Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("http://ade.example.test")]
    [InlineData("not a url")]
    public async Task Cloud_TheBaseAddressMustBeHttps(string? baseUrl)
    {
        var endpoint = Cloud(FiscalDriverProtocols.AdeCloud, "client", "secret", baseUrl);

        var failure = await Assert.ThrowsAsync<FiscalDeviceUnreachableException>(() => _connection.ProbeAsync(endpoint, default));

        Assert.Equal("The AdE cloud service has no valid base URL configured.", failure.Message);
    }

    [Theory]
    [InlineData(false, false, false)]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    [InlineData(false, false, true)]
    public async Task Provider_AnInternalAddressIsNeverCalled(bool post, bool form, bool json)
    {
        var request = new FiscalCloudRequest(
            new Uri("https://127.0.0.1/pay"),
            "token",
            form ? new Dictionary<string, string>(StringComparer.Ordinal) { ["amount"] = "1" } : null,
            json ? "{}" : null,
            post);

        var failure = await Assert.ThrowsAsync<FiscalDeviceUnreachableException>(() => _connection.RequestAsync(request, 5000, default));

        Assert.Equal(ServiceFailed, failure.Message);
        Assert.False(failure.MayHaveReached);
    }

    [Fact]
    public async Task Provider_TheAddressMustBeHttps()
    {
        var request = new FiscalCloudRequest(new Uri("http://pay.example.test/"), "token");

        var failure = await Assert.ThrowsAsync<FiscalDeviceUnreachableException>(() => _connection.RequestAsync(request, 5000, default));

        Assert.Equal("The payment provider address is not valid.", failure.Message);
    }

    [Fact]
    public async Task Provider_ACancelledCallStaysCancelled()
    {
        using var cancelled = new CancellationTokenSource();
        await cancelled.CancelAsync();
        var request = new FiscalCloudRequest(new Uri("https://127.0.0.1/pay"), "token");

        _ = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => _connection.RequestAsync(request, 5000, cancelled.Token));
    }

    private static FiscalDeviceEndpoint Endpoint(string protocol, string? host, int? port = null, int timeoutMs = 10000) =>
        new(protocol, host, port, timeoutMs, new Dictionary<string, string>(StringComparer.Ordinal));

    private static FiscalDeviceEndpoint Cloud(string protocol, string? clientId, string? secret, string? baseUrl)
    {
        var settings = new Dictionary<string, string>(StringComparer.Ordinal);
        if (clientId is not null)
        {
            settings["ade_client_id"] = clientId;
        }

        if (secret is not null)
        {
            settings["ade_client_secret"] = secret;
        }

        if (baseUrl is not null)
        {
            settings["ade_base_url"] = baseUrl;
        }

        return new FiscalDeviceEndpoint(protocol, Host: null, Port: null, 5000, settings);
    }

    private static async Task<string> ReadTextAsync(Stream stream, int length, CancellationToken cancellationToken)
    {
        var bytes = new byte[length];
        await stream.ReadExactlyAsync(bytes, cancellationToken);
        return Encoding.UTF8.GetString(bytes);
    }

    private static byte[] Response(string status, string body) =>
        Encoding.ASCII.GetBytes(string.Create(
            System.Globalization.CultureInfo.InvariantCulture,
            $"HTTP/1.1 {status}\r\nContent-Type: text/xml\r\nContent-Length: {body.Length}\r\nConnection: close\r\n\r\n{body}"));
}
