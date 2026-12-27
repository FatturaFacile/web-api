// <copyright file="HttpOaiAttachmentDownloader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.OpenApiInvoice;

namespace FatturaFacile.Infrastructure.OpenApiInvoice;

/// <summary>Downloads a signed address. No credential is sent; the client refuses redirects and limits the size.</summary>
/// <param name="client">The HTTP client.</param>
public sealed class HttpOaiAttachmentDownloader(HttpClient client) : IOaiAttachmentDownloader
{
    /// <inheritdoc/>
    public Task<(int Status, ReadOnlyMemory<byte>? Content)> DownloadAsync(Uri address, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(address);
        return DownloadCoreAsync(address, cancellationToken);
    }

    private async Task<(int Status, ReadOnlyMemory<byte>? Content)> DownloadCoreAsync(Uri address, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await client.GetAsync(address, cancellationToken).ConfigureAwait(false);
            var status = (int)response.StatusCode;
            return response.IsSuccessStatusCode
                ? (status, await response.Content.ReadAsByteArrayAsync(cancellationToken).ConfigureAwait(false))
                : (status, null);
        }
        catch (HttpRequestException)
        {
            // Not reached, or larger than the limit of the client.
            return (0, null);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return (0, null);
        }
    }
}
