// <copyright file="GetSpcCharacteristicQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>Handles <see cref="GetSpcCharacteristicQuery"/>.</summary>
/// <param name="book">The characteristic book.</param>
public sealed class GetSpcCharacteristicQueryHandler(SpcCharacteristicBook book) : IRequestHandler<GetSpcCharacteristicQuery, SpcCharacteristicDto>
{
    /// <inheritdoc/>
    public Task<SpcCharacteristicDto> Handle(GetSpcCharacteristicQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SpcCharacteristicDto> HandleCoreAsync(GetSpcCharacteristicQuery request, CancellationToken cancellationToken)
    {
        var characteristic = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return book.Describe(characteristic);
    }
}
