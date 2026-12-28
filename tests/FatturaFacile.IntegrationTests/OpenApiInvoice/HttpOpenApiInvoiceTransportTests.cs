// <copyright file="HttpOpenApiInvoiceTransportTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Text.Json.Nodes;
using FatturaFacile.Application.OpenApiInvoice;
using FatturaFacile.Infrastructure.OpenApiInvoice;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.OpenApiInvoice;

/// <summary>Retries, headers and failures of the typed client.</summary>
[SuppressMessage("IDisposableAnalyzers.Correctness", "IDISP014:Use a single instance of HttpClient", Justification = "Each test drives its own fake handler.")]
public sealed class HttpOpenApiInvoiceTransportTests
{
    private static readonly OaiGatewayTarget Target = new("production", "tok-abcdefgh", 5);

    /// <summary>Reads are retried on server errors, submissions are not.</summary>
    /// <param name="method">The method.</param>
    /// <param name="status">The status.</param>
    /// <param name="attempts">The expected attempts.</param>
    /// <returns>A task.</returns>
    [Theory]
    [InlineData("GET", HttpStatusCode.BadGateway, 3)]
    [InlineData("POST", HttpStatusCode.BadGateway, 1)]
    [InlineData("POST", HttpStatusCode.TooManyRequests, 3)]
    [InlineData("GET", HttpStatusCode.Unauthorized, 1)]
    public async Task Send_RetriesByMethodAndStatus(string method, HttpStatusCode status, int attempts)
    {
        using var handler = new RoutedHttpHandler(_ => new HttpResponseMessage(status) { Content = new StringContent("not json") });
        using var client = new HttpClient(handler);
        var transport = Create(client);

        JsonObject? body = string.Equals(method, "POST", StringComparison.Ordinal) ? [] : null;

        var reply = await transport.SendAsync(Target, new OaiGatewayRequest(method, "/IT-configurations", "/IT-configurations", body), CancellationToken.None);

        Assert.Equal(attempts, reply.Attempts);
        Assert.Equal((int)status, reply.Status);
        Assert.False(reply.IsSuccess);
        Assert.Null(reply.Body);
        Assert.StartsWith(method + " https://live.invalid/IT-configurations", handler.Requests[0], StringComparison.Ordinal);
    }

    /// <summary>A network failure is status 0; the token is sent as a bearer credential.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Send_UnreachableAndAuthorized()
    {
        using var broken = new RoutedHttpHandler(_ => throw new HttpRequestException("down"));
        using var brokenClient = new HttpClient(broken);
        using var working = new RoutedHttpHandler(_ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(/*lang=json,strict*/ "{\"success\":true,\"data\":[{}]}") });
        using var workingClient = new HttpClient(working);

        var unreachable = await Create(brokenClient).SendAsync(Target, OaiGatewayRequest.ListConfigurations("IT"), CancellationToken.None);
        var reply = await Create(workingClient).SendAsync(Target, OaiGatewayRequest.CreateConfiguration("IT", []), CancellationToken.None);

        Assert.Equal(0, unreachable.Status);
        Assert.True(reply.IsSuccess);
        Assert.Single(reply.Records());
        Assert.Equal("tok-abcdefgh", working.LastAuthorization?.Parameter);
    }

    private static HttpOpenApiInvoiceTransport Create(HttpClient client) =>
        new(client, Options.Create(new OpenApiInvoiceOptions { ProductionBaseUrl = "https://live.invalid/", RetryBaseMilliseconds = 0 }));
}
