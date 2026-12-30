// <copyright file="OpenApiInvoiceTransportFormatTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDISP014 // Test doubles: the clients wrap a scripted handler and live as long as the test.

using System.Net;
using System.Net.Http.Headers;
using FatturaFacile.Application.OpenApiInvoice;
using FatturaFacile.Infrastructure.OpenApiInvoice;
using FatturaFacile.IntegrationTests.Networking;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.Helpers;

/// <summary>The files, the XML bodies, the retry delay and the time limit of the typed client.</summary>
public sealed class OpenApiInvoiceTransportFormatTests
{
    private static readonly OaiGatewayTarget Target = new("sandbox", "token", 1);

    [Theory]
    [InlineData(HttpStatusCode.OK, 3)]
    [InlineData(HttpStatusCode.NotFound, 0)]
    public async Task Send_AFileIsReadOnlyFromASuccessfulAnswer(HttpStatusCode status, int length)
    {
        string? contentType = null;
        string? header = null;
        var handler = new AsyncHandler((request, _) =>
        {
            contentType = request.Content?.Headers.ContentType?.MediaType;
            header = request.Headers.GetValues("X-Test").Single();
            return Task.FromResult(new HttpResponseMessage(status) { Content = new ByteArrayContent([1, 2, 3]) });
        });
        var request = new OaiGatewayRequest("GET", "/file", "/file")
        {
            Accept = "application/pdf",
            Headers = new Dictionary<string, string>(StringComparer.Ordinal) { ["X-Test"] = "yes" },
        };

        var reply = await Transport(handler).SendAsync(Target, request, default);

        Assert.Equal(((int)status, length), (reply.Status, reply.Content.Length));
        Assert.Equal(("application/pdf", "yes"), (contentType, header));
    }

    [Fact]
    public async Task Send_AnXmlDocumentGoesOutAsXml()
    {
        string? contentType = null;
        var handler = new AsyncHandler((request, _) =>
        {
            contentType = request.Content?.Headers.ContentType?.MediaType;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(string.Empty) });
        });

        var reply = await Transport(handler).SendAsync(Target, new OaiGatewayRequest("POST", "/invoices", "/invoices") { Xml = "<a/>" }, default);

        Assert.Equal("application/xml", contentType);
        Assert.Null(reply.Body);
    }

    [Fact]
    public async Task Send_WaitsAsLongAsTheServiceAsks()
    {
        var calls = 0;
        var handler = new AsyncHandler((_, _) =>
        {
            var response = new HttpResponseMessage(++calls == 1 ? HttpStatusCode.TooManyRequests : HttpStatusCode.OK);
            response.Headers.RetryAfter = new RetryConditionHeaderValue(TimeSpan.FromSeconds(1));
            return Task.FromResult(response);
        });

        var reply = await Transport(handler).SendAsync(Target, new OaiGatewayRequest("GET", "/list", "/list"), default);

        Assert.Equal((200, 2), (reply.Status, reply.Attempts));
        Assert.True(reply.DurationMs >= 900);
    }

    [Fact]
    public async Task Send_ASilentServiceIsNotReached()
    {
        var reply = await Transport(AsyncHandler.Silent()).SendAsync(Target, new OaiGatewayRequest("POST", "/invoices", "/invoices"), default);

        Assert.Equal((0, 1), (reply.Status, reply.Attempts));
    }

    private static HttpOpenApiInvoiceTransport Transport(HttpMessageHandler handler) =>
        new(new HttpClient(handler), Options.Create(new OpenApiInvoiceOptions { SandboxBaseUrl = "https://sandbox.invalid/", RetryBaseMilliseconds = 0 }));
}
