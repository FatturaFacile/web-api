// <copyright file="CompaniesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class CompaniesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task List_ReturnsAPageAndDistinctValues()
    {
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(ApiFactory.AdminEmail);

        using var page = await client.GetAsync(new Uri("/api/v1/companies?per_page=5&sort_by=code&sort_dir=asc", UriKind.Relative));
        using var values = await client.GetAsync(new Uri("/api/v1/companies?grid_values=code", UriKind.Relative));
        var pageBody = await page.ReadJsonAsync();
        var valuesBody = await values.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        Assert.Equal(5, pageBody.GetProperty("meta").GetProperty("per_page").GetInt32());
        Assert.True(pageBody.GetProperty("data").GetArrayLength() >= 1);
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal("code", valuesBody.GetProperty("meta").GetProperty("column").GetString());
    }

    [Fact]
    public async Task CreateGetAndConflict()
    {
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(ApiFactory.AdminEmail);
        var payload = new { code = "NEWCO", legal_name = "New Co SA", country = "CH", currency = "CHF" };

        using var created = await client.PostAsJsonAsync("/api/v1/companies", payload);
        var id = (await created.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();
        using var fetched = await client.GetAsync(new Uri($"/api/v1/companies/{id}", UriKind.Relative));
        using var duplicate = await client.PostAsJsonAsync("/api/v1/companies", payload);
        using var missing = await client.GetAsync(new Uri($"/api/v1/companies/{Guid.CreateVersion7()}", UriKind.Relative));

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.EndsWith($"/api/v1/companies/{id}", created.Headers.Location!.ToString(), StringComparison.Ordinal);
        Assert.Equal("NEWCO", (await fetched.ReadJsonAsync()).GetProperty("data").GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        Assert.Equal("company_code_taken", (await duplicate.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Create_InvalidData_IsAValidationProblem()
    {
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(ApiFactory.AdminEmail);

        using var invalid = await client.PostAsJsonAsync("/api/v1/companies", new { code = string.Empty, legal_name = string.Empty });
        using var malformed = await client.PostAsync(new Uri("/api/v1/companies", UriKind.Relative), new StringContent("{ not json", Encoding.UTF8, "application/json"));
        var errors = (await invalid.ReadJsonAsync()).GetProperty("errors");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.True(errors.TryGetProperty("code", out _));
        Assert.True(errors.TryGetProperty("legal_name", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, malformed.StatusCode);
        Assert.Equal("validation_failed", (await malformed.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Create_WithIdempotencyKey_ReplaysAndRejectsReuse()
    {
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(ApiFactory.AdminEmail);

        using var first = await SendAsync(client, "idem-1", new { code = "IDEM", legal_name = "Idem SA", country = "CH", currency = "CHF" });
        using var replay = await SendAsync(client, "idem-1", new { code = "IDEM", legal_name = "Idem SA", country = "CH", currency = "CHF" });
        using var reused = await SendAsync(client, "idem-1", new { code = "OTHER", legal_name = "Other SA", country = "CH", currency = "CHF" });
        using var invalidKey = await SendAsync(client, new string('k', 300), new { code = "LONG", legal_name = "Long SA" });
        using var failed = await SendAsync(client, "idem-2", new { code = string.Empty, legal_name = string.Empty });
        using var retried = await SendAsync(client, "idem-2", new { code = "RETRY", legal_name = "Retry SA", country = "CH", currency = "CHF" });

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
        Assert.Equal(first.Headers.Location, replay.Headers.Location);
        Assert.Equal(await first.Content.ReadAsStringAsync(), await replay.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reused.StatusCode);
        Assert.Equal("idempotency_key_reused", (await reused.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("idempotency_invalid_key", (await invalidKey.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, failed.StatusCode);
        Assert.Equal(HttpStatusCode.Created, retried.StatusCode);
    }

    private static Task<HttpResponseMessage> SendAsync(HttpClient client, string key, object payload)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/companies") { Content = JsonContent.Create(payload) };
        request.Headers.Add("Idempotency-Key", key);
        return client.SendAsync(request);
    }
}
