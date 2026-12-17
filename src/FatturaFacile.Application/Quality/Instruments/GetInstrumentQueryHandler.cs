// <copyright file="GetInstrumentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.Instruments;

/// <summary>Handles <see cref="GetInstrumentQuery"/>.</summary>
/// <param name="book">The instrument book.</param>
public sealed class GetInstrumentQueryHandler(InstrumentBook book) : IRequestHandler<GetInstrumentQuery, InstrumentDto>
{
    /// <inheritdoc/>
    public Task<InstrumentDto> Handle(GetInstrumentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InstrumentDto> HandleCoreAsync(GetInstrumentQuery request, CancellationToken cancellationToken)
    {
        var instrument = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(instrument, cancellationToken).ConfigureAwait(false);
    }
}
