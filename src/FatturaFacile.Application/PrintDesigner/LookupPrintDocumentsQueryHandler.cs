// <copyright file="LookupPrintDocumentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Handles <see cref="LookupPrintDocumentsQuery"/>.</summary>
/// <param name="lookup">The document lookup.</param>
public sealed class LookupPrintDocumentsQueryHandler(PrintDocumentLookupService lookup)
    : IRequestHandler<LookupPrintDocumentsQuery, IReadOnlyList<PrintDocumentLookupItemDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PrintDocumentLookupItemDto>> Handle(LookupPrintDocumentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var type = request.Filter.DocumentType;
        return string.IsNullOrWhiteSpace(type)
            ? Task.FromResult<IReadOnlyList<PrintDocumentLookupItemDto>>([])
            : lookup.LookupAsync(type, request.Filter.Search, cancellationToken);
    }
}
