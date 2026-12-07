// <copyright file="UsTaxTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Helpers of the US sales tax HTTP tests: the routes, body builders and calls that create jurisdictions, rates, nexuses and
/// exemption certificates through the API.
/// </summary>
public static class UsTaxTestSupport
{
    /// <summary>
    /// The route of the US sales tax endpoints.
    /// </summary>
    public const string UsTaxRoot = Root + "/us-tax";

    /// <summary>
    /// The route of the jurisdictions.
    /// </summary>
    public const string UsTaxJurisdictionsRoot = UsTaxRoot + "/jurisdictions";

    /// <summary>
    /// The route of the rates.
    /// </summary>
    public const string UsTaxRatesRoot = UsTaxRoot + "/rates";

    /// <summary>
    /// The route of the nexuses.
    /// </summary>
    public const string UsTaxNexusRoot = UsTaxRoot + "/nexus";

    /// <summary>
    /// The route of the exemption certificates.
    /// </summary>
    public const string UsTaxCertificatesRoot = UsTaxRoot + "/exemption-certificates";

    /// <summary>
    /// The route of the calculation.
    /// </summary>
    public const string UsTaxCalculateRoot = UsTaxRoot + "/calculate";

    /// <summary>
    /// The route of the lookup.
    /// </summary>
    public const string UsTaxLookupRoot = UsTaxRoot + "/lookup";

    /// <summary>
    /// The route of the preload.
    /// </summary>
    public const string UsTaxPreloadRoot = UsTaxRoot + "/preload";

    /// <summary>
    /// Builds the body of a jurisdiction.
    /// </summary>
    /// <param name="code">The code.</param>
    /// <param name="state">The state.</param>
    /// <param name="level">The level.</param>
    /// <param name="county">The county.</param>
    /// <param name="city">The city.</param>
    /// <param name="zipPrefix">The ZIP prefix.</param>
    /// <returns>The body.</returns>
    public static object JurisdictionBody(string code, string state = "CA", string level = "state", string? county = null, string? city = null, string? zipPrefix = null) => new
    {
        code,
        name = "Jurisdiction " + code,
        state,
        level,
        county,
        city,
        zip_prefix = zipPrefix,
    };

    /// <summary>
    /// Builds the body of a rate.
    /// </summary>
    /// <param name="percent">The rate in percent.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day, or <see langword="null"/>.</param>
    /// <param name="shipping">Whether the rate applies to the shipping charge.</param>
    /// <returns>The body.</returns>
    public static object RateBody(decimal percent = 7.25m, string from = "2020-01-01", string? to = null, bool shipping = false) => new
    {
        rate_percent = percent,
        effective_from = from,
        effective_to = to,
        applies_to_shipping = shipping,
    };

    /// <summary>
    /// Builds the body of a nexus.
    /// </summary>
    /// <param name="state">The state.</param>
    /// <param name="established">The start day.</param>
    /// <param name="ended">The end day, or <see langword="null"/>.</param>
    /// <returns>The body.</returns>
    public static object NexusBody(string state = "CA", string established = "2020-01-01", string? ended = null) => new
    {
        state,
        nexus_type = "physical",
        established_on = established,
        ended_on = ended,
        registration_number = "REG-1",
        sales_threshold = 100000,
        transactions_threshold = 200,
    };

    /// <summary>
    /// Builds the body of an exemption certificate.
    /// </summary>
    /// <param name="contact">The customer.</param>
    /// <param name="state">The state.</param>
    /// <param name="jurisdiction">The jurisdiction, or <see langword="null"/>.</param>
    /// <returns>The body.</returns>
    public static object CertificateBody(Guid contact, string state = "CA", string? jurisdiction = null) => new
    {
        contact_id = contact,
        state,
        jurisdiction_id = jurisdiction,
        certificate_number = "CERT-1",
        issued_on = "2025-01-01",
    };

    /// <summary>
    /// Creates a jurisdiction through the API.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="body">The body.</param>
    /// <returns>The jurisdiction.</returns>
    public static Task<JsonElement> CreateJurisdictionAsync(this HttpClient client, object body) => client.CreateAsync(UsTaxJurisdictionsRoot, body);

    /// <summary>
    /// Adds a rate to a jurisdiction through the API.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="jurisdictionId">The jurisdiction.</param>
    /// <param name="body">The body.</param>
    /// <returns>The rate.</returns>
    public static Task<JsonElement> CreateRateAsync(this HttpClient client, string jurisdictionId, object body) =>
        client.CreateAsync($"{UsTaxJurisdictionsRoot}/{jurisdictionId}/rates", body);

    /// <summary>
    /// Creates a jurisdiction with a rate through the API.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="code">The code.</param>
    /// <param name="state">The state.</param>
    /// <param name="level">The level.</param>
    /// <param name="percent">The rate in percent.</param>
    /// <param name="locator">The county, city or ZIP prefix the level needs.</param>
    /// <param name="shipping">Whether the rate applies to the shipping charge.</param>
    /// <returns>The identifier of the jurisdiction.</returns>
    public static Task<string> CreateTaxedJurisdictionAsync(this HttpClient client, string code, string state, string level, decimal percent, string? locator = null, bool shipping = false)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateTaxedJurisdictionCoreAsync(client, code, state, level, percent, locator, shipping);
    }

    /// <summary>
    /// Creates a nexus through the API.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="body">The body.</param>
    /// <returns>The nexus.</returns>
    public static Task<JsonElement> CreateNexusAsync(this HttpClient client, object body) => client.CreateAsync(UsTaxNexusRoot, body);

    /// <summary>
    /// Creates an exemption certificate through the API.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="body">The body.</param>
    /// <returns>The certificate.</returns>
    public static Task<JsonElement> CreateCertificateAsync(this HttpClient client, object body) => client.CreateAsync(UsTaxCertificatesRoot, body);

    /// <summary>
    /// Sends a DELETE with an idempotency key.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="path">The path.</param>
    /// <param name="key">The idempotency key.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> DeleteIdempotentAsync(this HttpClient client, string path, string key)
    {
        ArgumentNullException.ThrowIfNull(client);
        var request = new HttpRequestMessage(HttpMethod.Delete, path);
        request.Headers.Add("Idempotency-Key", key);
        return client.SendAsync(request);
    }

    /// <summary>
    /// Reads the sorted field names of the "errors" object of a response.
    /// </summary>
    /// <param name="response">The response.</param>
    /// <returns>The field names.</returns>
    public static Task<IReadOnlyList<string>> UsTaxErrorKeysAsync(HttpResponseMessage response)
    {
        ArgumentNullException.ThrowIfNull(response);
        return ErrorKeysCoreAsync(response);
    }

    private static async Task<string> CreateTaxedJurisdictionCoreAsync(HttpClient client, string code, string state, string level, decimal percent, string? locator, bool shipping)
    {
        var county = string.Equals(level, "county", StringComparison.Ordinal) ? locator : null;
        var city = string.Equals(level, "city", StringComparison.Ordinal) ? locator : null;
        var zipPrefix = string.Equals(level, "special", StringComparison.Ordinal) ? locator : null;
        var jurisdiction = await client.CreateJurisdictionAsync(JurisdictionBody(code, state, level, county, city, zipPrefix));
        var id = jurisdiction.Id();
        _ = await client.CreateRateAsync(id, RateBody(percent, shipping: shipping));
        return id;
    }

    private static async Task<IReadOnlyList<string>> ErrorKeysCoreAsync(HttpResponseMessage response) =>
        [.. (await response.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal)];
}
