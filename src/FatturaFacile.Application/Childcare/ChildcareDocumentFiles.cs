// <copyright file="ChildcareDocumentFiles.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Childcare;

namespace FatturaFacile.Application.Childcare;

/// <summary>
/// The files of the folder of a child: only PDF and images, recognised by their content, stored encrypted because they can hold
/// health data.
/// </summary>
/// <param name="store">The file store.</param>
/// <param name="protector">The field protection.</param>
public sealed class ChildcareDocumentFiles(IChildcareFileStore store, ISecretProtector protector)
{
    /// <summary>The largest file accepted, in bytes.</summary>
    public const int MaximumBytes = 10 * 1024 * 1024;

    /// <summary>Recognises the type of a file from its first bytes.</summary>
    /// <param name="content">The content.</param>
    /// <returns>The content type and extension, or null when the file is neither a PDF nor a JPEG or PNG image.</returns>
    public static (string ContentType, string Extension)? Detect(ReadOnlySpan<byte> content)
    {
        if (content.StartsWith("%PDF"u8))
        {
            return ("application/pdf", ".pdf");
        }

        if (content.StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF]))
        {
            return ("image/jpeg", ".jpg");
        }

        return content.StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47]) ? ("image/png", ".png") : null;
    }

    /// <summary>Returns the SHA-256 of a file as hexadecimal text.</summary>
    /// <param name="content">The content.</param>
    /// <returns>The hash.</returns>
    public static string Hash(ReadOnlySpan<byte> content) => Convert.ToHexStringLower(SHA256.HashData(content));

    /// <summary>Stores a file encrypted.</summary>
    /// <param name="path">The relative path.</param>
    /// <param name="content">The content.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task SaveAsync(string path, ReadOnlyMemory<byte> content, CancellationToken cancellationToken) =>
        store.SaveAsync(path, Encoding.UTF8.GetBytes(protector.Protect(Convert.ToBase64String(content.Span))), cancellationToken);

    /// <summary>Returns the file of a document for download, under a safe name.</summary>
    /// <param name="document">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The document has no file.</exception>
    public Task<ChildcareFileDto> OpenAsync(ChildcareChildDocument document, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(document);
        return OpenCoreAsync(document, cancellationToken);
    }

    /// <summary>Reads a stored file.</summary>
    /// <param name="path">The relative path.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The content, or null when the file is gone.</returns>
    public async Task<byte[]?> ReadAsync(string path, CancellationToken cancellationToken)
    {
        var stored = await store.ReadAsync(path, cancellationToken).ConfigureAwait(false);
        return stored is null ? null : Convert.FromBase64String(protector.Unprotect(Encoding.UTF8.GetString(stored)));
    }

    private async Task<ChildcareFileDto> OpenCoreAsync(ChildcareChildDocument document, CancellationToken cancellationToken)
    {
        if (document.FilePath is not { } path
            || await ReadAsync(path, cancellationToken).ConfigureAwait(false) is not { } content)
        {
            throw ChildcareErrors.NotFound();
        }

        var title = string.Concat(document.Title.Select(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '_' or '-' ? c : '_'));
        return new ChildcareFileDto(content, document.MimeType ?? "application/octet-stream", title + Path.GetExtension(path));
    }
}
