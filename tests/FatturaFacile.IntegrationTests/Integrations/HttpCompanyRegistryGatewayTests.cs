// <copyright file="HttpCompanyRegistryGatewayTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using FatturaFacile.Infrastructure.SupplierMaster;
using Microsoft.Extensions.Options;

#pragma warning disable IDISP014 // Test doubles: the clients wrap a scripted handler that lives as long as the test.

namespace FatturaFacile.IntegrationTests.Integrations;

public sealed class HttpCompanyRegistryGatewayTests
{
    [Theory]
    [InlineData(null, "secret")]
    [InlineData("user", null)]
    public async Task Zefix_WithoutCredentialsIsUnavailable(string? user, string? password)
    {
        using var handler = new Stub(HttpStatusCode.OK, "[]");
        using var client = new HttpClient(handler);
        var gateway = new HttpCompanyRegistryGateway(client, Options.Create(new CompanyRegistryOptions { ZefixUsername = user, ZefixPassword = password }));

        Assert.Null(await gateway.SearchZefixAsync("123456789", name: null, CancellationToken.None));
        Assert.Null(handler.Requested);
    }

    [Fact]
    public async Task Zefix_ReadsTheCompaniesWithTheirOptionalFields()
    {
        const string body = /*lang=json,strict*/ """[ { "name": "Alfa", "uid": "CHE1", "legalSeat": "Bern", "legalForm": { "shortName": { "de": "AG" } }, "status": "active" }, { "name": "Beta", "legalForm": { "shortName": "GmbH" }, "status": "CANCELLED" }, { "name": 5, "legalForm": "SA" }, { "legalForm": {} } ]""";
        using var handler = new Stub(HttpStatusCode.OK, body);
        using var client = new HttpClient(handler);

        var companies = await Gateway(client).SearchZefixAsync(uid: null, "a", CancellationToken.None);

        Assert.Equal(4, companies!.Count);
        Assert.Equal(("Alfa", "CHE1", "Bern", "AG", true), (companies[0].Name, companies[0].Uid, companies[0].LegalSeat, companies[0].LegalForm, companies[0].Active));
        Assert.False(companies[1].Active);
        Assert.Null(companies[1].LegalForm);
        Assert.Null(companies[2].Name);
        Assert.True(companies[3].Active);
        Assert.Equal(HttpMethod.Post, handler.Method);
    }

    [Theory]
    [InlineData(HttpStatusCode.NotFound, "", 0)]
    [InlineData(HttpStatusCode.InternalServerError, "", null)]
    [InlineData(HttpStatusCode.OK, "{}", null)]
    [InlineData(HttpStatusCode.OK, "<html>", null)]
    public async Task Zefix_ByNumberTellsAnUnknownCompanyFromAnUnavailableRegistry(HttpStatusCode status, string body, int? expected)
    {
        using var handler = new Stub(status, body);
        using var client = new HttpClient(handler);

        var companies = await Gateway(client).SearchZefixAsync("123456789", name: null, CancellationToken.None);

        Assert.Equal(expected, companies?.Count);
        Assert.Equal(HttpMethod.Get, handler.Method);
    }

    [Fact]
    public async Task Vies_ReadsTheAnswerOrReportsTheRegistryUnavailable()
    {
        using var valid = new Stub(HttpStatusCode.OK, /*lang=json,strict*/ """{ "isValid": true, "name": "Alfa", "address": 5 }""");
        using var invalid = new Stub(HttpStatusCode.OK, /*lang=json,strict*/ """{ "isValid": false }""");
        using var other = new Stub(HttpStatusCode.OK, "{}");
        using var list = new Stub(HttpStatusCode.OK, "[]");
        using var failed = new Stub(HttpStatusCode.BadGateway, string.Empty);
        using var down = new Stub(status: null, string.Empty);

        var answer = await Vies(valid);

        Assert.Equal((true, "Alfa", null), (answer!.Valid, answer.Name, answer.Address));
        Assert.False((await Vies(invalid))!.Valid);
        Assert.Null(await Vies(other));
        Assert.Null(await Vies(list));
        Assert.Null(await Vies(failed));
        Assert.Null(await Vies(down));
    }

    private static async Task<Application.SupplierMaster.ViesAnswer?> Vies(Stub handler)
    {
        using var client = new HttpClient(handler, disposeHandler: false);
        return await Gateway(client).CheckVatAsync("IT", "123", CancellationToken.None);
    }

    private static HttpCompanyRegistryGateway Gateway(HttpClient client) =>
        new(client, Options.Create(new CompanyRegistryOptions { ZefixUsername = "user", ZefixPassword = "secret" }));

    private sealed class Stub(HttpStatusCode? status, string body) : HttpMessageHandler
    {
        public Uri? Requested { get; private set; }

        public HttpMethod? Method { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requested = request.RequestUri;
            Method = request.Method;
            return status is { } code
                ? Task.FromResult(new HttpResponseMessage(code) { Content = new StringContent(body, Encoding.UTF8, "application/json") })
                : throw new HttpRequestException("down");
        }
    }
}
