// <copyright file="MalformedRequestTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using FatturaFacile.IntegrationTests.Sweeps;

namespace FatturaFacile.IntegrationTests.Api;

/// <summary>Requests that used to end in an unhandled server error are refused with a client error.</summary>
/// <param name="factory">The API under test.</param>
public sealed class MalformedRequestTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string WrongTypes = """{"status":3,"technician_id":5,"product_id":7}""";

    [Theory]
    [InlineData("api/v1/contract-authoring/clauses")]
    [InlineData("api/v1/pos-terminal/terminals")]
    public async Task ArrayBody_WhereAnObjectIsExpected_IsAValidationFailure(string path)
    {
        using var client = await SweepClient.OwnerAsync(factory, "malformed");

        using var response = await SendAsync(client, HttpMethod.Post, path, "[]");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await ErrorsAsync(response)).TryGetProperty("body", out _));
    }

    [Theory]
    [InlineData("api/v1/dms/documents")]
    [InlineData("api/v1/exports/imports")]
    public async Task Upload_WithoutAnyContent_IsAValidationFailure(string path)
    {
        using var client = await SweepClient.OwnerAsync(factory, "malformed");

        using var response = await SendAsync(client, HttpMethod.Post, path, json: null);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }

    [Theory]
    [InlineData("api/v1/portal/tickets")]
    [InlineData("api/v1/portal/tickets/unknown/reply/11111111-1111-1111-1111-111111111111")]
    public async Task RouteWithJsonAndMultipartActions_WithoutAnyContent_IsAnUnsupportedMediaType(string path)
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var response = await SendAsync(client, HttpMethod.Post, path, json: null);

        Assert.Equal(HttpStatusCode.UnsupportedMediaType, response.StatusCode);
    }

    [Theory]
    [InlineData("POST", "api/v1/cmms/work-orders", "status")]
    [InlineData("PUT", "api/v1/cmms/work-orders/11111111-1111-1111-1111-111111111111", "status")]
    [InlineData("POST", "api/v1/cmms/work-orders/11111111-1111-1111-1111-111111111111/assign", "technician_id")]
    [InlineData("POST", "api/v1/cmms/work-orders/11111111-1111-1111-1111-111111111111/parts", "product_id")]
    public async Task WorkOrderFieldOfTheWrongType_IsReportedOnThatField(string method, string path, string field)
    {
        using var client = await SweepClient.OwnerAsync(factory, "malformed");

        using var response = await SendAsync(client, new HttpMethod(method), path, WrongTypes);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await ErrorsAsync(response)).TryGetProperty(field, out _));
    }

    private static async Task<HttpResponseMessage> SendAsync(HttpClient client, HttpMethod method, string path, string? json)
    {
        using var request = new HttpRequestMessage(method, new Uri(path, UriKind.Relative));
        if (json is not null)
        {
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");
        }

        return await client.SendAsync(request);
    }

    private static async Task<JsonElement> ErrorsAsync(HttpResponseMessage response)
    {
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return document.RootElement.GetProperty("errors").Clone();
    }
}
