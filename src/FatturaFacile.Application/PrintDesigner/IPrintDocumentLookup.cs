// <copyright file="IPrintDocumentLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Lists the stored documents of a kind that a designer can pick to preview a template.</summary>
public interface IPrintDocumentLookup
{
    /// <summary>Tells whether the lookup serves a document type.</summary>
    /// <param name="documentType">The document type.</param>
    /// <returns><see langword="true"/> when the documents of the type are stored records.</returns>
    public bool Supports(string documentType);

    /// <summary>Lists the most recent documents of the company.</summary>
    /// <param name="search">Text the document number must contain, if any.</param>
    /// <param name="limit">The most documents to list.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The documents, newest first.</returns>
    public Task<IReadOnlyList<PrintDocumentLookupItemDto>> LookupAsync(string? search, int limit, CancellationToken cancellationToken);
}
