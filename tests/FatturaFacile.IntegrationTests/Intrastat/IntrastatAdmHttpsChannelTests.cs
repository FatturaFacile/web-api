// <copyright file="IntrastatAdmHttpsChannelTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDISP014 // Test doubles: the clients wrap a scripted handler and live as long as the test.

using System.Net;
using System.Text;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Intrastat;
using FatturaFacile.Infrastructure.Intrastat;
using FatturaFacile.IntegrationTests.Networking;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.Intrastat;

/// <summary>The delivery of the INTRASTAT file to the customs telematic service, against a scripted handler.</summary>
public sealed class IntrastatAdmHttpsChannelTests
{
    private static readonly byte[] File = Encoding.ASCII.GetBytes("record\r\n");

    [Theory]
    [InlineData("none", null)]
    [InlineData("bearer", "Bearer the-token")]
    [InlineData("basic", "Basic dXNlcjpwYXNz")]
    public async Task Transmit_PostsTheFileAndReturnsTheProtocol(string auth, string? authorization)
    {
        string? sent = null;
        var handler = new RoutedHttpHandler(request =>
        {
            sent = request.Headers.Authorization?.ToString()
                + "|" + request.Headers.GetValues("X-File-Name").Single()
                + "|" + request.Content!.Headers.ContentType;
            return Answer(HttpStatusCode.OK, """{"protocol":" P-123 "}""");
        });
        var channel = Channel(handler, o => o.Auth = auth);

        var receipt = await channel.TransmitAsync("file.scambi", File, default);

        Assert.Equal("P-123", receipt.ProtocolNumber);
        Assert.Contains("HTTP 200", receipt.Detail, StringComparison.Ordinal);
        Assert.Equal(authorization + "|file.scambi|text/plain; charset=US-ASCII", sent);
        Assert.Equal("record\r\n", handler.LastBody);
        Assert.Equal((IntrastatTransmissionChannels.Adm, "adm_https"), (channel.Code, channel.Name));
    }

    [Fact]
    public async Task Transmit_ReadsANumericProtocolFromTheConfiguredProperty()
    {
        var handler = new RoutedHttpHandler(_ => Answer(HttpStatusCode.Accepted, """{"number":42}"""));

        var receipt = await Channel(handler, o => o.ProtocolJsonKey = "number").TransmitAsync("f", File, default);

        Assert.Equal("42", receipt.ProtocolNumber);
    }

    [Theory]
    [InlineData("")]
    [InlineData("[1]")]
    [InlineData("{}")]
    [InlineData("""{"protocol":"  "}""")]
    [InlineData("""{"protocol":"1234567890123456789012345678901"}""")]
    public async Task Transmit_AnAnswerWithoutAProtocolIsNotADelivery(string body)
    {
        var handler = new RoutedHttpHandler(_ => Answer(HttpStatusCode.OK, body));

        var failure = await Assert.ThrowsAsync<UpstreamFailureException>(() => Channel(handler).TransmitAsync("f", File, default));

        Assert.Equal("intrastat_transmission_failed", failure.Code);
        Assert.Contains("without a protocol", failure.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Transmit_ARefusalCarriesTheStatus()
    {
        var handler = new RoutedHttpHandler(_ => Answer(HttpStatusCode.Forbidden, "{}"));

        var failure = await Assert.ThrowsAsync<UpstreamFailureException>(() => Channel(handler).TransmitAsync("f", File, default));

        Assert.Equal("The ADM service refused the file (HTTP 403).", failure.Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("http://adm.example.test/")]
    [InlineData("adm")]
    public async Task Transmit_WithoutAnHttpsEndpointSendsNothing(string? url)
    {
        var handler = new RoutedHttpHandler(_ => Answer(HttpStatusCode.OK, "{}"));

        var failure = await Assert.ThrowsAsync<UpstreamFailureException>(() => Channel(handler, o => o.Url = url).TransmitAsync("f", File, default));

        Assert.Equal("The ADM https endpoint is not configured.", failure.Message);
        Assert.Empty(handler.Requests);
    }

    [Theory]
    [InlineData(false, "The ADM service could not be reached.")]
    [InlineData(true, "The ADM service did not answer in time.")]
    public async Task Transmit_ATransportFailureIsAnUpstreamFailure(bool timeout, string message)
    {
        var handler = new RoutedHttpHandler(_ => throw (timeout ? new TaskCanceledException() : new HttpRequestException("refused")));

        var failure = await Assert.ThrowsAsync<UpstreamFailureException>(() => Channel(handler).TransmitAsync("f", File, default));

        Assert.Equal(message, failure.Message);
    }

    [Fact]
    public async Task Transmit_ACancelledCallStaysCancelled()
    {
        using var cancelled = new CancellationTokenSource();
        await cancelled.CancelAsync();

        _ = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Channel(AsyncHandler.Silent()).TransmitAsync("f", File, cancelled.Token));
    }

    private static HttpResponseMessage Answer(HttpStatusCode status, string body) => new(status) { Content = new StringContent(body) };

    private static IntrastatAdmHttpsChannel Channel(HttpMessageHandler handler, Action<IntrastatAdmOptions>? configure = null)
    {
        var options = new IntrastatAdmOptions { Url = "https://adm.example.test/upload", Token = "the-token", Username = "user", Password = "pass" };
        configure?.Invoke(options);
        return new IntrastatAdmHttpsChannel(new HttpClient(handler), Options.Create(options));
    }
}
