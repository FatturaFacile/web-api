// <copyright file="HttpCompanyRegistryGatewayTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDISP014 // A test double without sockets.
using System.Net;
using System.Text;
using FatturaFacile.Infrastructure.SupplierMaster;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.Application.SupplierMaster;

/// <summary>The Zefix and VIES clients against a scripted server.</summary>
public sealed class HttpCompanyRegistryGatewayTests
{
    /// <summary>Zefix without credentials is not called.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Zefix_WithoutCredentialsIsUnavailable()
    {
        using var handler = new Scripted(HttpStatusCode.OK, "[]");
        using var client = new HttpClient(handler);

        var found = await Gateway(client, credentials: false).SearchZefixAsync("116281710", null, CancellationToken.None);

        Assert.Null(found);
        Assert.Null(handler.Requested);
    }

    /// <summary>Zefix reads companies, takes 404 as unknown and any other failure as unavailable.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Zefix_ReadsTheAnswer()
    {
        using var listed = new Scripted(HttpStatusCode.OK, "[{\"name\":\"Alpha SA\",\"uid\":\"CHE116281710\",\"legalSeat\":\"Lugano\",\"legalForm\":{\"shortName\":{\"de\":\"AG\"}},\"status\":\"CANCELLED\"}]");
        using var absent = new Scripted(HttpStatusCode.NotFound, string.Empty);
        using var broken = new Scripted(HttpStatusCode.OK, "not json");
        using var listedClient = new HttpClient(listed);
        using var absentClient = new HttpClient(absent);
        using var brokenClient = new HttpClient(broken);

        var companies = await Gateway(listedClient).SearchZefixAsync(null, "Alpha", CancellationToken.None);
        var none = await Gateway(absentClient).SearchZefixAsync("116281710", null, CancellationToken.None);
        var failed = await Gateway(brokenClient).SearchZefixAsync("116281710", null, CancellationToken.None);

        var company = Assert.Single(companies!);
        Assert.Equal("AG", company.LegalForm);
        Assert.False(company.Active);
        Assert.Empty(none!);
        Assert.Null(failed);
    }

    /// <summary>VIES reads the validity, and reports a server error as unavailable.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Vies_ReadsTheAnswer()
    {
        using var valid = new Scripted(HttpStatusCode.OK, "{\"isValid\":true,\"name\":\"Alpha\",\"address\":\"Milano\"}");
        using var down = new Scripted(HttpStatusCode.BadGateway, string.Empty);
        using var validClient = new HttpClient(valid);
        using var downClient = new HttpClient(down);

        var answer = await Gateway(validClient).CheckVatAsync("IT", "00743110157", CancellationToken.None);
        var none = await Gateway(downClient).CheckVatAsync("IT", "00743110157", CancellationToken.None);

        Assert.True(answer!.Valid);
        Assert.Equal("Milano", answer.Address);
        Assert.Null(none);
    }

    private static HttpCompanyRegistryGateway Gateway(HttpClient client, bool credentials = true) => new(
        client,
        Options.Create(new CompanyRegistryOptions { ZefixUsername = credentials ? "user" : null, ZefixPassword = credentials ? "pass" : null }));

    private sealed class Scripted(HttpStatusCode status, string body) : HttpMessageHandler
    {
        public Uri? Requested { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requested = request.RequestUri;
            return Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") });
        }
    }
}
