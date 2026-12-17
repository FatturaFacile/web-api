// <copyright file="DownloadDocumentVersionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>Reads a file version.</summary>
/// <param name="guard">The guard.</param>
/// <param name="versions">The versions.</param>
/// <param name="store">The store.</param>
public sealed partial class DownloadDocumentVersionQueryHandler(DocumentGuard guard, IRepository<TechnicalDocumentVersion> versions, IPlmDocumentStore store)
    : IRequestHandler<DownloadDocumentVersionQuery, DocumentDownload>
{
    [GeneratedRegex("[^A-Za-z0-9._-]+", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex UnsafeCharacters { get; }

    /// <inheritdoc/>
    public Task<DocumentDownload> Handle(DownloadDocumentVersionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DocumentDownload> HandleCoreAsync(DownloadDocumentVersionQuery request, CancellationToken cancellationToken)
    {
        var document = await guard.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var documentId = document.Id;
        var number = request.Version;
        var version = (await versions.ListAsync(v => v.DocumentId == documentId && v.Version == number, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw PlmErrors.DocumentFileNotFound();
        var content = await store.ReadAsync(version.StoragePath, cancellationToken).ConfigureAwait(false) ?? throw PlmErrors.DocumentFileNotFound();
        var checksum = Convert.ToHexStringLower(SHA256.HashData(content));
        return string.Equals(checksum, version.ChecksumSha256, StringComparison.Ordinal)
            ? new DocumentDownload(UnsafeCharacters.Replace(version.FileName, "-"), version.MimeType, version.Extension, checksum, content)
            : throw PlmErrors.DocumentChecksumMismatch();
    }
}
