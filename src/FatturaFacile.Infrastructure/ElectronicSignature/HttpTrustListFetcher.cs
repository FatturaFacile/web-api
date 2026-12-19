// <copyright file="HttpTrustListFetcher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Net.Sockets;
using FatturaFacile.Application.ElectronicSignature;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.ElectronicSignature;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.ElectronicSignature;

/// <summary>
/// Downloads a trusted list from its publisher over HTTPS. The list of a source is read, then the lists it points to (the European
/// list of lists leads to the lists of the member states). A pointer to a plain HTTP address, to a local host or to a private network is
/// ignored, so that a list cannot make the platform call into its own network; a list that fails is skipped and does not stop the others.
/// </summary>
/// <param name="client">The HTTP client.</param>
/// <param name="options">The addresses and the limits.</param>
public sealed class HttpTrustListFetcher(HttpClient client, IOptions<SignatureTrustListOptions> options) : ITrustListFetcher
{
    /// <summary>Tells whether the platform may call an address that a list points to: HTTPS and a public host.</summary>
    /// <param name="uri">The address.</param>
    /// <returns>True when the address may be called.</returns>
    public static bool IsPublicHttps(Uri uri)
    {
        ArgumentNullException.ThrowIfNull(uri);
        return string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal) && !IsLocalName(uri.Host) && IsPublicHost(uri.Host);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<TrustListCertificate>> FetchAsync(string source, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(source);
        return FetchCoreAsync(source, cancellationToken);
    }

    private static bool IsLocalName(string host) =>
        host.Equals("localhost", StringComparison.OrdinalIgnoreCase)
        || host.EndsWith(".localhost", StringComparison.OrdinalIgnoreCase)
        || host.EndsWith(".local", StringComparison.OrdinalIgnoreCase);

    private static bool IsPublicHost(string host) => !IPAddress.TryParse(host.Trim('[', ']'), out var address) || IsPublic(address);

    private static bool IsPublic(IPAddress address) =>
        !IPAddress.IsLoopback(address) && !IsUnspecified(address) && !IsIPv6Local(address) && !IsPrivateV4(address);

    private static bool IsUnspecified(IPAddress address) => address.Equals(IPAddress.Any) || address.Equals(IPAddress.IPv6Any);

    private static bool IsIPv6Local(IPAddress address) => address.IsIPv6LinkLocal || address.IsIPv6SiteLocal || address.IsIPv6UniqueLocal;

    private static bool IsPrivateV4(IPAddress address) =>
        address.AddressFamily == AddressFamily.InterNetwork
        && address.GetAddressBytes() is [0 or 10, ..] or [172, >= 16 and <= 31, ..] or [192, 168, ..] or [169, 254, ..];

    private static async Task CopyLimitedAsync(Stream source, Stream target, int limit, CancellationToken cancellationToken)
    {
        var chunk = new byte[81920];
        long total = 0;
        int read;
        while ((read = await source.ReadAsync(chunk, cancellationToken).ConfigureAwait(false)) > 0)
        {
            total += read;
            if (total > limit)
            {
                throw new UpstreamFailureException("signature_trust_list_too_large", "The trusted list is too large.");
            }

            await target.WriteAsync(chunk.AsMemory(0, read), cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<IReadOnlyList<TrustListCertificate>> FetchCoreAsync(string source, CancellationToken cancellationToken)
    {
        var settings = options.Value;
        var address = string.Equals(source, SignatureTrustSources.Eu, StringComparison.Ordinal) ? settings.EuUrl : settings.ChUrl;
        if (!Uri.TryCreate(address, UriKind.Absolute, out var root) || !string.Equals(root.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal))
        {
            throw new UpstreamFailureException("signature_trust_list_not_configured", $"The \"{source}\" trusted list has no HTTPS address configured.");
        }

        var main = await LoadAsync(root, cancellationToken).ConfigureAwait(false);
        var certificates = new List<TrustListCertificate>(main.Certificates);
        var pointers = main.Pointers.Where(p => IsPublicHttps(p) && p != root).Distinct().Take(Math.Max(0, settings.MaxDocuments)).ToList();
        var skipped = 0;
        foreach (var pointer in pointers)
        {
            try
            {
                certificates.AddRange((await LoadAsync(pointer, cancellationToken).ConfigureAwait(false)).Certificates);
            }
            catch (UpstreamFailureException)
            {
                skipped++;
            }
        }

        return certificates.Count == 0
            ? throw new UpstreamFailureException(
                "signature_trust_list_empty",
                string.Create(CultureInfo.InvariantCulture, $"The \"{source}\" trusted list holds no qualified trust service ({skipped} of {pointers.Count} linked lists could not be read)."))
            : certificates;
    }

    private async Task<TrustListDocument> LoadAsync(Uri address, CancellationToken cancellationToken)
    {
        var settings = options.Value;
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(Math.Max(1, settings.TimeoutSeconds)));
        try
        {
            using var response = await client.GetAsync(address, HttpCompletionOption.ResponseHeadersRead, timeout.Token).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                throw new UpstreamFailureException("signature_trust_list_unreachable", string.Create(CultureInfo.InvariantCulture, $"The trusted list answered {(int)response.StatusCode}."));
            }

            if (response.Content.Headers.ContentLength is { } length && length > settings.MaxBytes)
            {
                throw new UpstreamFailureException("signature_trust_list_too_large", "The trusted list is too large.");
            }

            var stream = await response.Content.ReadAsStreamAsync(timeout.Token).ConfigureAwait(false);
            await using (stream.ConfigureAwait(false))
            {
                var buffer = new MemoryStream();
                await using (buffer.ConfigureAwait(false))
                {
                    await CopyLimitedAsync(stream, buffer, settings.MaxBytes, timeout.Token).ConfigureAwait(false);
                    buffer.Position = 0;
                    return TrustListParser.Parse(buffer);
                }
            }
        }
        catch (HttpRequestException exception)
        {
            throw new UpstreamFailureException("signature_trust_list_unreachable", $"The trusted list cannot be reached: {exception.Message}");
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new UpstreamFailureException("signature_trust_list_unreachable", "The trusted list did not answer in time.");
        }
    }
}
