// <copyright file="DmsVersionFinder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Finds the versions of a document.</summary>
/// <param name="versions">The versions.</param>
public sealed class DmsVersionFinder(IRepository<DmsDocumentVersion> versions)
{
    /// <summary>Finds a version by its identifier.</summary>
    /// <param name="documentId">The document.</param>
    /// <param name="versionId">The version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The version found.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The document has no such version.</exception>
    public async Task<DmsDocumentVersion> RequireAsync(Guid documentId, Guid versionId, CancellationToken cancellationToken) =>
        (await versions.ListAsync(v => v.DocumentId == documentId && v.Id == versionId, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
        ?? throw DmsDocumentErrors.VersionNotFound();

    /// <summary>Finds a version by its number.</summary>
    /// <param name="documentId">The document.</param>
    /// <param name="number">The number of the version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The version.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The document has no such version.</exception>
    public async Task<DmsDocumentVersion> RequireNumberAsync(Guid documentId, int number, CancellationToken cancellationToken) =>
        (await versions.ListAsync(v => v.DocumentId == documentId && v.VersionNumber == number, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
        ?? throw DmsDocumentErrors.VersionNotFound();

    /// <summary>Finds the current version of a document.</summary>
    /// <param name="document">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The current version.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The document has no file.</exception>
    public Task<DmsDocumentVersion> RequireCurrentAsync(DmsDocument document, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(document);
        return RequireCurrentCoreAsync(document, cancellationToken);
    }

    private async Task<DmsDocumentVersion> RequireCurrentCoreAsync(DmsDocument document, CancellationToken cancellationToken) =>
        (await versions.ListAsync(v => v.DocumentId == document.Id && v.VersionNumber == document.CurrentVersion, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
        ?? throw DmsDocumentErrors.NoFile();
}
