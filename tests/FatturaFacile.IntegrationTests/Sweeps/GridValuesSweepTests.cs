// <copyright file="GridValuesSweepTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Sweeps;

/// <summary>
/// Asks every list route for the distinct values of a column ("grid_values") and then for its page: the two answer shapes of the grid protocol.
/// </summary>
/// <remarks>Both shapes are asked here because the merged coverage counts, per shard, how many sides of a branch ran.</remarks>
/// <param name="factory">The API host.</param>
public sealed class GridValuesSweepTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Query = "?grid_values=id";

    [Fact]
    public async Task ListRoutes_AnswerDistinctValuesInTheValuesEnvelope()
    {
        using var owner = await SweepClient.OwnerAsync(factory, "grid");
        using var admin = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(ApiFactory.AdminEmail);
        var routes = ApiRouteCatalog.Read(factory.Services)
            .Where(r => !r.HasParameters && string.Equals(r.Method, "GET", StringComparison.Ordinal))
            .ToList();
        var failures = new List<string>();
        var answered = 0;

        foreach (var route in routes)
        {
            using var response = await owner.GetAsync(new Uri(route.Path + Query, UriKind.Relative), HttpCompletionOption.ResponseHeadersRead);
            var values = response.StatusCode == HttpStatusCode.OK && await IsValuesEnvelopeAsync(response);
            var client = owner;
            if (!values)
            {
                client = admin;
                using var retry = await admin.GetAsync(new Uri(route.Path + Query, UriKind.Relative), HttpCompletionOption.ResponseHeadersRead);
                values = retry.StatusCode == HttpStatusCode.OK && await IsValuesEnvelopeAsync(retry);
                if (retry.StatusCode == HttpStatusCode.InternalServerError)
                {
                    failures.Add($"500 {route.Pattern}");
                }
            }

            if (values)
            {
                answered++;
                using var page = await client.GetAsync(new Uri(route.Path, UriKind.Relative), HttpCompletionOption.ResponseHeadersRead);
                if (page.StatusCode == HttpStatusCode.InternalServerError)
                {
                    failures.Add($"500 {route.Pattern} (page)");
                }
            }
        }

        Assert.True(failures.Count == 0, string.Join('\n', failures));
        Assert.True(answered >= 100, string.Create(CultureInfo.InvariantCulture, $"Only {answered} of {routes.Count} GET routes answered with column values."));
    }

    private static async Task<bool> IsValuesEnvelopeAsync(HttpResponseMessage response)
    {
        if (!string.Equals(response.Content.Headers.ContentType?.MediaType, "application/json", StringComparison.Ordinal))
        {
            return false;
        }

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return IsValuesEnvelope(document.RootElement);
    }

    private static bool IsValuesEnvelope(JsonElement root) =>
        root.ValueKind == JsonValueKind.Object
        && root.TryGetProperty("meta", out var meta)
        && IsColumnMeta(meta)
        && root.GetProperty("data").ValueKind == JsonValueKind.Array;

    private static bool IsColumnMeta(JsonElement meta) =>
        meta.ValueKind == JsonValueKind.Object
        && meta.TryGetProperty("column", out var column)
        && string.Equals(column.GetString(), "id", StringComparison.Ordinal);
}
