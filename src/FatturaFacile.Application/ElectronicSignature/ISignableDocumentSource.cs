// <copyright file="ISignableDocumentSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>
/// Renders a business document of one kind (quote, purchase order, contract...) for signature. The module that owns the document
/// registers its source; a kind without a source cannot be sent for signature.
/// </summary>
public interface ISignableDocumentSource
{
    /// <summary>Gets the kind of document, see <see cref="Domain.ElectronicSignature.SignableTypes"/>.</summary>
    public string Type { get; }

    /// <summary>Finds and renders a document.</summary>
    /// <param name="id">The document.</param>
    /// <param name="locale">The language of the rendering.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The document, or <see langword="null"/> when it does not exist.</returns>
    public Task<SignableDocument?> FindAsync(Guid id, string locale, CancellationToken cancellationToken);
}
