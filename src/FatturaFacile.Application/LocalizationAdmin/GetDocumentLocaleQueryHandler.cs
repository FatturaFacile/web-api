// <copyright file="GetDocumentLocaleQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Handles <see cref="GetDocumentLocaleQuery"/>.</summary>
/// <param name="store">The store.</param>
public sealed class GetDocumentLocaleQueryHandler(DocumentLocaleStore store) : IRequestHandler<GetDocumentLocaleQuery, DocumentLocaleDto>
{
    /// <inheritdoc/>
    public Task<DocumentLocaleDto> Handle(GetDocumentLocaleQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return store.AccessAsync(request.Type, request.Id, locale: null, cancellationToken);
    }
}
