// <copyright file="IntrastatAdmHttpsChannel.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Intrastat;
using FatturaFacile.Domain.Intrastat;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.Intrastat;

/// <summary>
/// Delivers the file with an https POST to the endpoint of the customs telematic service of the deployment. The endpoint is
/// configuration, never user input; the authentication and the answer are to be confirmed with the service contract of the sender.
/// </summary>
/// <param name="client">The HTTP client.</param>
/// <param name="options">The options.</param>
public sealed class IntrastatAdmHttpsChannel(HttpClient client, IOptions<IntrastatAdmOptions> options) : IIntrastatTransmissionChannel
{
    private const int ProtocolMax = 30;
    private const string FailureCode = "intrastat_transmission_failed";

    /// <inheritdoc/>
    public string Code => IntrastatTransmissionChannels.Adm;

    /// <inheritdoc/>
    public string Name => "adm_https";

    /// <inheritdoc/>
    public async Task<IntrastatTransmissionReceipt> TransmitAsync(string fileName, ReadOnlyMemory<byte> content, CancellationToken cancellationToken)
    {
        var settings = options.Value;
        if (!Uri.TryCreate(settings.Url, UriKind.Absolute, out var url) || !string.Equals(url.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal))
        {
            throw Failure("The ADM https endpoint is not configured.");
        }

        using var request = new HttpRequestMessage(HttpMethod.Post, url) { Content = new ByteArrayContent(content.ToArray()) };
        request.Content.Headers.ContentType = new MediaTypeHeaderValue("text/plain") { CharSet = "US-ASCII" };
        request.Headers.Add("X-File-Name", fileName);
        request.Headers.Authorization = Authorization(settings);
        try
        {
            using var response = await client.SendAsync(request, cancellationToken).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                throw Failure(string.Create(CultureInfo.InvariantCulture, $"The ADM service refused the file (HTTP {(int)response.StatusCode})."));
            }

            var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            var protocol = ProtocolOf(body, settings.ProtocolJsonKey)
                ?? throw Failure("The ADM service answered without a protocol: the delivery is not confirmed.");
            return new IntrastatTransmissionReceipt(protocol, string.Create(CultureInfo.InvariantCulture, $"Accepted by the ADM service (HTTP {(int)response.StatusCode})."));
        }
        catch (HttpRequestException exception)
        {
            throw new UpstreamFailureException("The ADM service could not be reached.", exception);
        }
        catch (TaskCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            throw new UpstreamFailureException("The ADM service did not answer in time.", exception);
        }
    }

    private static UpstreamFailureException Failure(string message) => new(FailureCode, message);

    private static AuthenticationHeaderValue? Authorization(IntrastatAdmOptions settings) => settings.Auth switch
    {
        "bearer" => new AuthenticationHeaderValue("Bearer", settings.Token),
        "basic" => new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{settings.Username}:{settings.Password}"))),
        _ => null,
    };

    private static string? ProtocolOf(string body, string key)
    {
        try
        {
            using var document = JsonDocument.Parse(body);
            if (document.RootElement.ValueKind != JsonValueKind.Object || !document.RootElement.TryGetProperty(key, out var value))
            {
                return null;
            }

            var text = value.ValueKind == JsonValueKind.String ? value.GetString()!.Trim() : value.GetRawText();
            return text.Length is > 0 and <= ProtocolMax ? text : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
