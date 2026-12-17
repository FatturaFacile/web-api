// <copyright file="GetNcrQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.Ncrs;

/// <summary>Handles <see cref="GetNcrQuery"/>.</summary>
/// <param name="book">The NCR book.</param>
public sealed class GetNcrQueryHandler(NcrBook book) : IRequestHandler<GetNcrQuery, NcrDto>
{
    /// <inheritdoc />
    public Task<NcrDto> Handle(GetNcrQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NcrDto> HandleCoreAsync(GetNcrQuery request, CancellationToken cancellationToken) =>
        book.Describe(await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false));
}
