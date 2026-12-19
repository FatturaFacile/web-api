// <copyright file="VerifyDocumentVersionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Domain.Exceptions;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="VerifyDocumentVersionQuery"/>: a file that is gone or cannot be decrypted is not intact.</summary>
/// <param name="access">Who may do what.</param>
/// <param name="finder">The document finder.</param>
/// <param name="versionFinder">The version finder.</param>
/// <param name="reader">The vault reader.</param>
public sealed class VerifyDocumentVersionQueryHandler(DmsAccess access, DmsDocumentFinder finder, DmsVersionFinder versionFinder, DmsFileReader reader)
    : IRequestHandler<VerifyDocumentVersionQuery, DmsVersionVerificationDto>
{
    /// <inheritdoc/>
    public Task<DmsVersionVerificationDto> Handle(VerifyDocumentVersionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsVersionVerificationDto> HandleCoreAsync(VerifyDocumentVersionQuery request, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var document = await finder.RequireVisibleAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        var version = await versionFinder.RequireAsync(document.Id, request.VersionId, cancellationToken).ConfigureAwait(false);
        string? current;
        try
        {
            var file = await reader.ReadAsync(version, cancellationToken).ConfigureAwait(false);
            current = Convert.ToHexStringLower(SHA256.HashData(file.Content.Span));
        }
        catch (EntityNotFoundException)
        {
            current = null;
        }
        catch (CryptographicException)
        {
            current = null;
        }

        return new DmsVersionVerificationDto(version.Sha256, current, string.Equals(current, version.Sha256, StringComparison.Ordinal));
    }
}
