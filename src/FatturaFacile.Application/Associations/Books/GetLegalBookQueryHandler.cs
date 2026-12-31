// <copyright file="GetLegalBookQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Books;

/// <summary>Handles <see cref="GetLegalBookQuery"/>.</summary>
/// <param name="books">The book builder.</param>
public sealed class GetLegalBookQueryHandler(
    LegalBookBuilder books)
    : IRequestHandler<GetLegalBookQuery, LegalBookDto>
{
    /// <inheritdoc/>
    public Task<LegalBookDto> Handle(GetLegalBookQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return books.BuildAsync(request.Book, request.Year, cancellationToken);
    }
}
