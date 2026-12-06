// <copyright file="CrmCrossCuttingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class CrmCrossCuttingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static int _sequence = 100;

    public static TheoryData<string, string> Reads { get; } = new()
    {
        { "GET", "/clients" },
        { "GET", "/suppliers" },
        { "GET", "/contacts" },
        { "GET", "/contacts/{c}" },
        { "GET", "/contacts/{c}/addresses" },
        { "GET", "/contacts/{c}/persons" },
        { "GET", "/contacts/{c}/hierarchy" },
        { "GET", "/contacts/{c}/overview" },
        { "GET", "/contacts/{c}/statement" },
        { "GET", "/contacts/{c}/statistics" },
        { "GET", "/portal-settings" },
    };

    public static TheoryData<string, string> Writes { get; } = new()
    {
        { "POST", "/contacts" },
        { "PUT", "/contacts/{c}" },
        { "PATCH", "/contacts/{c}" },
        { "DELETE", "/contacts/{c}" },
        { "POST", "/contacts/{c}/addresses" },
        { "PUT", "/contacts/{c}/addresses/{a}" },
        { "DELETE", "/contacts/{c}/addresses/{a}" },
        { "POST", "/contacts/{c}/addresses/{a}/default" },
        { "POST", "/contacts/{c}/persons" },
        { "PUT", "/contacts/{c}/persons/{p}" },
        { "DELETE", "/contacts/{c}/persons/{p}" },
        { "POST", "/contacts/{c}/fiscal/verify" },
        { "POST", "/contacts/{c}/statement/email" },
        { "PUT", "/portal-settings" },
    };

    public static TheoryData<string, string> All { get; } = Combine();

    [Theory]
    [MemberData(nameof(All))]
    public async Task EveryEndpoint_RequiresAuthentication(string method, string path)
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await SendAsync(anonymous, method, path);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(All))]
    public async Task EveryEndpoint_DeniesTheUserWithoutTheCrmModule(string method, string path)
    {
        var world = await factory.SeedCrmWorldAsync("CrmCross");
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);

        using var response = await SendAsync(denied, method, path);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal("module_access_denied", (await response.ReadJsonAsync()).Code());
    }

    [Theory]
    [MemberData(nameof(Writes))]
    public async Task ReadOnlyRole_CannotWrite(string method, string path)
    {
        var world = await factory.SeedCrmWorldAsync("CrmCross");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var response = await SendAsync(reader, method, path);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal("read_only_access", (await response.ReadJsonAsync()).Code());
    }

    [Theory]
    [MemberData(nameof(Reads))]
    public async Task ReadOnlyRole_CanRead(string method, string path)
    {
        var world = await factory.SeedCrmWorldAsync("CrmCross");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var response = await SendAsync(reader, method, path);

        Assert.NotEqual(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.NotEqual(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ReadOnlyRole_CanUseTheFiscalLookup()
    {
        var world = await factory.SeedCrmWorldAsync("CrmCross");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var response = await reader.PostAsJsonAsync($"{CrmTestSupport.Root}/fiscal/lookup", new { country = "IT", vat_number = "00743110157" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        var world = await factory.SeedCrmWorldAsync("CrmCross");
        using var client = factory.CreateHttpsClient();
        var token = await client.LoginWithCookieAsync(world.OwnerEmail);

        using var withoutToken = await client.PostAsJsonAsync(CrmApiExtensions.Contacts, ValidContact());
        using var withoutTokenDelete = await client.DeleteAtAsync($"{CrmApiExtensions.Contacts}/{Guid.CreateVersion7()}");
        using var request = new HttpRequestMessage(HttpMethod.Post, CrmApiExtensions.Contacts) { Content = JsonContent.Create(ValidContact()) };
        request.Headers.Add(ApiClientExtensions.XsrfHeader, token);
        using var withToken = await client.SendAsync(request);

        Assert.Equal(419, (int)withoutToken.StatusCode);
        Assert.Equal(419, (int)withoutTokenDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Created, withToken.StatusCode);
    }

    [Fact]
    public async Task CreateContact_WithIdempotencyKey_ReplaysTheStoredResponse()
    {
        var world = await factory.SeedCrmWorldAsync("CrmCross");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = ValidContact();

        await AssertReplayAsync(client, CrmApiExtensions.Contacts, body, ValidContact(), expectLocation: true);
    }

    [Fact]
    public async Task CreateAddress_WithIdempotencyKey_ReplaysTheStoredResponse()
    {
        var world = await factory.SeedCrmWorldAsync("CrmCross");
        var contact = await factory.AddContactAsync(world.Tenant, "Idempotent address");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var path = $"{CrmApiExtensions.Contacts}/{contact}/addresses";

        await AssertReplayAsync(
            client,
            path,
            new { type = "billing", street = "Via Roma", postal_code = "6900", city = "Lugano", country = "CH" },
            new { type = "billing", street = "Via Milano", postal_code = "6900", city = "Lugano", country = "CH" },
            expectLocation: false);
    }

    [Fact]
    public async Task CreatePerson_WithIdempotencyKey_ReplaysTheStoredResponse()
    {
        var world = await factory.SeedCrmWorldAsync("CrmCross");
        var contact = await factory.AddContactAsync(world.Tenant, "Idempotent person");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var path = $"{CrmApiExtensions.Contacts}/{contact}/persons";

        await AssertReplayAsync(client, path, new { last_name = "Rossi" }, new { last_name = "Bianchi" }, expectLocation: false);
    }

    private static TheoryData<string, string> Combine()
    {
        var data = new TheoryData<string, string>();
        foreach (var row in Reads)
        {
            data.Add((string)row[0], (string)row[1]);
        }

        foreach (var row in Writes)
        {
            data.Add((string)row[0], (string)row[1]);
        }

        data.Add("POST", "/fiscal/lookup");
        return data;
    }

    private static object ValidContact()
    {
        var n = Interlocked.Increment(ref _sequence).ToString(CultureInfo.InvariantCulture);
        return new { type = "customer", country = "CH", legal_type = "company", company_name = "Company " + n };
    }

    private static async Task AssertReplayAsync(HttpClient client, string path, object body, object other, bool expectLocation)
    {
        var key = "crm-" + Guid.NewGuid().ToString("N");

        using var first = await client.PostIdempotentAsync(path, body, key);
        using var replay = await client.PostIdempotentAsync(path, body, key);
        using var reused = await client.PostIdempotentAsync(path, other, key);
        var firstId = (await first.ReadJsonAsync()).GetProperty("data").Id();
        var replayBody = await replay.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.False(first.Headers.Contains("Idempotent-Replayed"));
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
        Assert.Equal(firstId, replayBody.GetProperty("data").Id());
        if (expectLocation)
        {
            Assert.Equal(first.Headers.Location, replay.Headers.Location);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, reused.StatusCode);
        Assert.Equal("idempotency_key_reused", (await reused.ReadJsonAsync()).Code());
    }

    private static async Task<HttpResponseMessage> SendAsync(HttpClient client, string method, string path)
    {
        var url = CrmTestSupport.Root + path
            .Replace("{c}", Guid.CreateVersion7().ToString(), StringComparison.Ordinal)
            .Replace("{a}", Guid.CreateVersion7().ToString(), StringComparison.Ordinal)
            .Replace("{p}", Guid.CreateVersion7().ToString(), StringComparison.Ordinal);
        using var request = new HttpRequestMessage(new HttpMethod(method), url);
        if (!string.Equals(method, "GET", StringComparison.Ordinal) && !string.Equals(method, "DELETE", StringComparison.Ordinal))
        {
            request.Content = JsonContent.Create(new { });
        }

        return await client.SendAsync(request);
    }
}
