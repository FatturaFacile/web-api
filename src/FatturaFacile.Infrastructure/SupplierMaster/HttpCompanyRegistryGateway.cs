// <copyright file="HttpCompanyRegistryGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.SupplierMaster;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.SupplierMaster;

/// <summary>Calls Zefix and VIES; any failure reports the registry as unavailable.</summary>
/// <param name="client">The HTTP client.</param>
/// <param name="options">The options.</param>
public sealed class HttpCompanyRegistryGateway(HttpClient client, IOptions<CompanyRegistryOptions> options) : ICompanyRegistryGateway
{
    private const int MaxCandidates = 20;

    /// <inheritdoc/>
    public async Task<IReadOnlyList<RegistryCompany>?> SearchZefixAsync(string? uid, string? name, CancellationToken cancellationToken)
    {
        var settings = options.Value;
        if (string.IsNullOrEmpty(settings.ZefixUsername) || string.IsNullOrEmpty(settings.ZefixPassword))
        {
            return null;
        }

        var target = uid is null ? "company/search" : "company/uid/CHE" + Uri.EscapeDataString(uid);
        using var request = new HttpRequestMessage(uid is null ? HttpMethod.Post : HttpMethod.Get, new Uri(settings.ZefixBaseUrl, target));
        request.Headers.Authorization = new AuthenticationHeaderValue(
            "Basic",
            Convert.ToBase64String(Encoding.UTF8.GetBytes(settings.ZefixUsername + ":" + settings.ZefixPassword)));
        if (uid is null)
        {
            request.Content = JsonContent.Create(new { name, activeOnly = false });
        }

        var (status, body) = await SendAsync(request, cancellationToken).ConfigureAwait(false);
        return (status, body) switch
        {
            (HttpStatusCode.NotFound, _) => [],
            (_, { ValueKind: JsonValueKind.Array } list) => [.. Enumerable.Range(0, Math.Min(list.GetArrayLength(), MaxCandidates)).Select(i => Company(list[i]))],
            _ => null,
        };
    }

    /// <inheritdoc/>
    public async Task<ViesAnswer?> CheckVatAsync(string countryCode, string vatNumber, CancellationToken cancellationToken)
    {
        var target = $"ms/{Uri.EscapeDataString(countryCode)}/vat/{Uri.EscapeDataString(vatNumber)}";
        using var request = new HttpRequestMessage(HttpMethod.Get, new Uri(options.Value.ViesBaseUrl, target));
        var (_, body) = await SendAsync(request, cancellationToken).ConfigureAwait(false);
        return body is { ValueKind: JsonValueKind.Object } answer && answer.TryGetProperty("isValid", out var valid)
            ? new ViesAnswer(valid.ValueKind == JsonValueKind.True, Text(answer, "name"), Text(answer, "address"))
            : null;
    }

    private static string? Text(JsonElement element, string property) =>
        element.TryGetProperty(property, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    private static RegistryCompany Company(JsonElement row)
    {
        string? legalForm = null;
        if (row.TryGetProperty("legalForm", out var form) && form.ValueKind == JsonValueKind.Object
            && form.TryGetProperty("shortName", out var names) && names.ValueKind == JsonValueKind.Object)
        {
            legalForm = Text(names, "de");
        }

        var status = Text(row, "status");
        return new RegistryCompany(
            Text(row, "name"),
            Text(row, "uid"),
            Text(row, "legalSeat"),
            legalForm,
            status is null || string.Equals(status, "ACTIVE", StringComparison.OrdinalIgnoreCase));
    }

    private async Task<(HttpStatusCode? Status, JsonElement? Body)> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await client.SendAsync(request, cancellationToken).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                return (response.StatusCode, null);
            }

            var body = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken).ConfigureAwait(false);
            return (response.StatusCode, body);
        }
        catch (Exception exception) when (exception is HttpRequestException or JsonException or TaskCanceledException && !cancellationToken.IsCancellationRequested)
        {
            return (null, null);
        }
    }
}
