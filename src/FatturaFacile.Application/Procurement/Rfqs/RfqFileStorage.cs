// <copyright file="RfqFileStorage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text.RegularExpressions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Names, hashes and moves the files of the RFQs (Laravel "RfqAttachmentStorageService").
/// </summary>
/// <param name="store">The file store.</param>
public sealed partial class RfqFileStorage(IRfqFileStore store)
{
    private const string FallbackName = "attachment.bin";
    private const int MaxNameLength = 200;
    private const string DefaultMimeType = "application/octet-stream";

    [GeneratedRegex("[^A-Za-z0-9._-]", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex UnsafeCharacters { get; }

    /// <summary>
    /// Reduces a client file name to a safe one: the base name, with every character outside letters, digits, dot, underscore
    /// and hyphen replaced by an underscore, at most 200 characters.
    /// </summary>
    /// <param name="fileName">The client file name.</param>
    /// <returns>The safe file name ("attachment.bin" when nothing is left).</returns>
    public static string Sanitize(string? fileName)
    {
        var normalized = (fileName ?? string.Empty).Replace('\\', '/');
        var baseName = normalized[(normalized.LastIndexOf(Path.AltDirectorySeparatorChar.ToString(), StringComparison.Ordinal) + 1)..];
        var cleaned = UnsafeCharacters.Replace(baseName, "_");
        return cleaned.Length == 0 ? FallbackName : cleaned[..Math.Min(cleaned.Length, MaxNameLength)];
    }

    /// <summary>
    /// Builds the storage directory of the files of an RFQ: "rfq-attachments/{tenant}/{rfq}" for its attachments, or
    /// "rfq-bid-attachments/{tenant}/{rfq}/{bid}" for the quote file of a bid.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="rfqId">The RFQ.</param>
    /// <param name="bidId">The bid, for the quote file of a bid.</param>
    /// <returns>The relative directory.</returns>
    public static string DirectoryOf(Guid? tenantId, Guid rfqId, Guid? bidId = null)
    {
        var parts = new List<string>
        {
            bidId is null ? "rfq-attachments" : "rfq-bid-attachments",
            tenantId?.ToString("D") ?? string.Empty,
            rfqId.ToString("D"),
        };
        if (bidId is { } bid)
        {
            parts.Add(bid.ToString("D"));
        }

        return string.Join(Path.AltDirectorySeparatorChar, parts);
    }

    /// <summary>
    /// Writes a file under a directory with a unique prefix.
    /// </summary>
    /// <param name="directory">The relative directory.</param>
    /// <param name="file">The file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Where and how the file was stored.</returns>
    public Task<StoredRfqFile> SaveAsync(string directory, RfqFile file, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        ArgumentNullException.ThrowIfNull(file);
        return SaveCoreAsync(directory, file, cancellationToken);
    }

    /// <summary>
    /// Reads a stored file.
    /// </summary>
    /// <param name="path">The relative storage path.</param>
    /// <param name="fileName">The file name to answer with.</param>
    /// <param name="mimeType">The MIME type to answer with.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    /// <exception cref="EntityNotFoundException">The file is no longer in the store (404).</exception>
    public Task<RfqFile> LoadAsync(string path, string fileName, string mimeType, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        return LoadCoreAsync(path, fileName, mimeType, cancellationToken);
    }

    /// <summary>
    /// Deletes a stored file (nothing happens when it is already gone).
    /// </summary>
    /// <param name="path">The relative storage path.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the file is gone.</returns>
    public Task DeleteAsync(string path, CancellationToken cancellationToken) => store.DeleteAsync(path, cancellationToken);

    private async Task<StoredRfqFile> SaveCoreAsync(string directory, RfqFile file, CancellationToken cancellationToken)
    {
        var name = Sanitize(file.FileName);
        var path = directory.TrimEnd(Path.AltDirectorySeparatorChar) + Path.AltDirectorySeparatorChar + Guid.CreateVersion7().ToString("D") + "_" + name;
        var content = file.Content.ToArray();
        await store.SaveAsync(path, content, cancellationToken).ConfigureAwait(false);
        var mime = string.IsNullOrWhiteSpace(file.ContentType) ? DefaultMimeType : file.ContentType;
        return new StoredRfqFile(name, mime, content.LongLength, path, Convert.ToHexStringLower(SHA256.HashData(content)));
    }

    private async Task<RfqFile> LoadCoreAsync(string path, string fileName, string mimeType, CancellationToken cancellationToken)
    {
        var content = await store.ReadAsync(path, cancellationToken).ConfigureAwait(false)
            ?? throw new EntityNotFoundException("Attachment file not found.");
        return new RfqFile(fileName, mimeType, content);
    }
}
