// <copyright file="IPrintDocumentData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Reads the data of a stored document for the preview of a template of one document type.</summary>
public interface IPrintDocumentData
{
    /// <summary>Gets a value indicating whether the source reads the documents of a type.</summary>
    /// <param name="documentType">The document type.</param>
    /// <returns><see langword="true"/> when the source supports the type.</returns>
    public bool Supports(string documentType);

    /// <summary>Reads a document.</summary>
    /// <param name="documentId">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The data, or <see langword="null"/> when the document does not exist or belongs to another company.</returns>
    public Task<PrintRenderData?> LoadAsync(Guid documentId, CancellationToken cancellationToken);
}
