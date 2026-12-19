// <copyright file="PrintDocumentLookupService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Finds the lookup that serves a document type.</summary>
/// <param name="lookups">The lookups.</param>
public sealed class PrintDocumentLookupService(IEnumerable<IPrintDocumentLookup> lookups)
{
    /// <summary>The most documents a lookup lists.</summary>
    public const int Limit = 20;

    /// <summary>Lists the documents of a type.</summary>
    /// <param name="documentType">The document type.</param>
    /// <param name="search">Text the document number must contain, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The documents; none for a type that has no stored records.</returns>
    public async Task<IReadOnlyList<PrintDocumentLookupItemDto>> LookupAsync(string documentType, string? search, CancellationToken cancellationToken)
    {
        var lookup = lookups.FirstOrDefault(candidate => candidate.Supports(documentType));
        return lookup is null ? [] : await lookup.LookupAsync(search, Limit, cancellationToken).ConfigureAwait(false);
    }
}
