// <copyright file="DmsDocumentLinkTarget.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Links a document to another document of the company.</summary>
/// <param name="documents">The documents.</param>
public sealed class DmsDocumentLinkTarget(IRepository<DmsDocument> documents) : IDmsLinkTarget
{
    /// <inheritdoc/>
    public string Type => "document";

    /// <inheritdoc/>
    public async Task<string?> FindLabelAsync(Guid id, CancellationToken cancellationToken) =>
        (await documents.GetByIdAsync(id, cancellationToken).ConfigureAwait(false))?.Title;
}
