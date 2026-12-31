// <copyright file="OaiAttachments.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>
/// The attachments of an invoice. The service hands out signed addresses that expire after about a day: the files are
/// fetched once and served from the store. Only https addresses of the configured hosts are followed.
/// </summary>
/// <param name="downloader">The downloader.</param>
/// <param name="files">The file store.</param>
/// <param name="clock">The clock.</param>
/// <param name="options">The options.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class OaiAttachments(
    IOaiAttachmentDownloader downloader,
    IOaiAttachmentStore files,
    IDateTimeProvider clock,
    IOptions<OpenApiInvoiceOptions> options,
    IUnitOfWork unitOfWork)
{
    private const string StoredPath = "stored_path";
    private const string Error = "download_error";

    /// <summary>Fetches every attachment not stored yet and saves the invoice. A failed file is noted and tried again later.</summary>
    /// <param name="row">The tracked invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task StoreAsync(OaiInvoice row, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(row);
        return StoreCoreAsync(row, cancellationToken);
    }

    /// <summary>Reads an attachment, fetching it first when needed.</summary>
    /// <param name="row">The tracked invoice.</param>
    /// <param name="index">The position in the list.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The invoice has no such attachment.</exception>
    /// <exception cref="OaiException">The file cannot be fetched any more (409).</exception>
    public Task<OaiFileDto> ReadAsync(OaiInvoice row, int index, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(row);
        return ReadCoreAsync(row, index, cancellationToken);
    }

    private static JsonArray List(OaiInvoice row) =>
        (string.IsNullOrWhiteSpace(row.AttachmentsJson) ? null : JsonNode.Parse(row.AttachmentsJson)) as JsonArray ?? [];

    private static bool IsSecure(Uri address) =>
        string.Equals(address.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal) && address.IsDefaultPort;

    private Uri? Allowed(string url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var address)
        && IsSecure(address)
        && IsKnownHost(address.Host)
            ? address
            : null;

    private bool IsKnownHost(string host) => options.Value.AttachmentHostSuffixes.Any(suffix =>
        host.Equals(suffix, StringComparison.OrdinalIgnoreCase) || host.EndsWith("." + suffix, StringComparison.OrdinalIgnoreCase));

    private async Task StoreCoreAsync(OaiInvoice row, CancellationToken cancellationToken)
    {
        var list = List(row);
        var changed = false;
        for (var index = 0; index < list.Count; index++)
        {
            if (list[index] is not JsonObject attachment
                || !string.IsNullOrEmpty(OaiText.Read(attachment, StoredPath))
                || OaiText.Read(attachment, "downloadUrl") is not { Length: > 0 } url)
            {
                continue;
            }

            changed = true;
            if (Allowed(url) is not { } address)
            {
                attachment[Error] = "url_refused";
                continue;
            }

            var (status, content) = await downloader.DownloadAsync(address, cancellationToken).ConfigureAwait(false);
            if (content is not { } bytes)
            {
                attachment[Error] = "HTTP " + status.ToString(CultureInfo.InvariantCulture);
                continue;
            }

            var given = OaiText.Read(attachment, "fileName") ?? "attachment";
            var extension = OaiText.FileSlug(Path.GetExtension(given).TrimStart('.'));
            var path = string.Create(
                CultureInfo.InvariantCulture,
                $"{row.TenantId:N}/{row.Id:N}/{index}_{OaiText.FileSlug(Path.GetFileNameWithoutExtension(given))}.{(extension.Length > 0 ? extension : "bin")}");
            await files.SaveAsync(path, bytes, cancellationToken).ConfigureAwait(false);
            attachment[StoredPath] = path;
            attachment["stored_at"] = clock.UtcNow.ToString("O", CultureInfo.InvariantCulture);
            _ = attachment.Remove(Error);
        }

        if (changed)
        {
            row.AttachmentsJson = list.ToJsonString();
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<ReadOnlyMemory<byte>?> StoredAsync(OaiInvoice row, int index, CancellationToken cancellationToken) =>
        OaiText.Read(List(row)[index] as JsonObject, StoredPath) is { Length: > 0 } path
            ? await files.ReadAsync(path, cancellationToken).ConfigureAwait(false)
            : null;

    private async Task<OaiFileDto> ReadCoreAsync(OaiInvoice row, int index, CancellationToken cancellationToken)
    {
        var list = List(row);
        if (index < 0 || index >= list.Count || list[index] is not JsonObject attachment)
        {
            throw OaiErrors.AttachmentNotFound();
        }

        var content = await StoredAsync(row, index, cancellationToken).ConfigureAwait(false);
        if (content is null)
        {
            // A file that went missing from the store is fetched again.
            if (attachment.Remove(StoredPath))
            {
                row.AttachmentsJson = list.ToJsonString();
            }

            await StoreCoreAsync(row, cancellationToken).ConfigureAwait(false);
            content = await StoredAsync(row, index, cancellationToken).ConfigureAwait(false);
        }

        return content is { } bytes
            ? new OaiFileDto(bytes, OaiText.Read(attachment, "mimeType") ?? "application/octet-stream", OaiText.Read(attachment, "fileName") ?? "attachment")
            : throw OaiErrors.AttachmentUnavailable();
    }
}
