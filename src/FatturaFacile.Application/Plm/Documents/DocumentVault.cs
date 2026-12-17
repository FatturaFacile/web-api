// <copyright file="DocumentVault.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>Stores the immutable, checksummed file versions of documents.</summary>
/// <param name="versions">The versions.</param>
/// <param name="store">The file store.</param>
/// <param name="currentUser">The user.</param>
/// <param name="clock">The clock.</param>
public sealed class DocumentVault(IRepository<TechnicalDocumentVersion> versions, IPlmDocumentStore store, ICurrentUserService currentUser, IDateTimeProvider clock)
{
    private const int MaxFileName = 255;

    /// <summary>Stores a new version of a document and makes it the current one.</summary>
    /// <param name="document">The document.</param>
    /// <param name="file">The file.</param>
    /// <param name="changeNote">The note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AddAsync(TechnicalDocument document, DocumentFile file, string? changeNote, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(file);
        return AddCoreAsync(document, file, changeNote, cancellationToken);
    }

    private static string BaseName(string fileName)
    {
        var name = fileName[(fileName.AsSpan().LastIndexOfAny('/', '\\') + 1)..];
        return name.Length > MaxFileName ? name[^MaxFileName..] : name;
    }

    private async Task AddCoreAsync(TechnicalDocument document, DocumentFile file, string? changeNote, CancellationToken cancellationToken)
    {
        var name = BaseName(file.FileName);
        var extension = Path.GetExtension(name).TrimStart('.').ToLowerInvariant();
        if (!PlmVocabulary.DocumentExtensions.Contains(extension, StringComparer.Ordinal))
        {
            throw PlmErrors.DocumentExtensionNotAllowed(extension);
        }

        var checksum = Convert.ToHexStringLower(SHA256.HashData(file.Content.Span));
        var documentId = document.Id;
        var current = document.CurrentVersion;
        if (await versions.AnyAsync(v => v.DocumentId == documentId && v.Version == current && v.ChecksumSha256 == checksum, cancellationToken).ConfigureAwait(false))
        {
            throw PlmErrors.DocumentIdenticalFile();
        }

        var number = current + 1;
        var path = $"plm/{document.TenantId:D}/documents/{documentId:D}/v{number.ToString(System.Globalization.CultureInfo.InvariantCulture)}-{Guid.CreateVersion7():D}.{extension}";
        await store.SaveAsync(path, file.Content, cancellationToken).ConfigureAwait(false);
        var version = new TechnicalDocumentVersion
        {
            DocumentId = documentId,
            Version = number,
            FileName = name,
            Extension = extension,
            MimeType = file.ContentType is { Length: > 0 and <= 120 } type ? type : null,
            SizeBytes = file.Content.Length,
            ChecksumSha256 = checksum,
            StoragePath = path,
            ChangeNote = changeNote,
        };
        await versions.AddAsync(version, cancellationToken).ConfigureAwait(false);
        document.CurrentVersion = number;
        DocumentTrail.Append(document, "version_added", currentUser.UserId, clock.UtcNow, changeNote, version);
    }
}
