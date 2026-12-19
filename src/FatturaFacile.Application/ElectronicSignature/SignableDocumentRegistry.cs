// <copyright file="SignableDocumentRegistry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>The sources of the business documents that can be sent for signature, by kind.</summary>
/// <param name="sources">The registered sources.</param>
public sealed class SignableDocumentRegistry(IEnumerable<ISignableDocumentSource> sources)
{
    /// <summary>Finds and renders a business document.</summary>
    /// <param name="type">The kind of document.</param>
    /// <param name="id">The identifier of the document.</param>
    /// <param name="locale">The language of the rendering.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The document.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">No source is registered for the kind.</exception>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The document does not exist.</exception>
    public async Task<SignableDocument> FindAsync(string type, Guid id, string locale, CancellationToken cancellationToken)
    {
        var source = sources.FirstOrDefault(s => string.Equals(s.Type, type, StringComparison.Ordinal)) ?? throw SignatureErrors.SourceUnavailable(type);
        return await source.FindAsync(id, locale, cancellationToken).ConfigureAwait(false) ?? throw SignatureErrors.DocumentNotFound();
    }
}
