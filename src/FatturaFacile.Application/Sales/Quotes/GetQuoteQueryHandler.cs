// <copyright file="GetQuoteQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Handles <see cref="GetQuoteQuery"/>.
/// </summary>
/// <param name="quotes">The quote repository.</param>
/// <param name="assembler">The DTO assembler.</param>
public sealed class GetQuoteQueryHandler(IRepository<Quote> quotes, QuoteAssembler assembler) : IRequestHandler<GetQuoteQuery, QuoteDto>
{
    /// <inheritdoc/>
    public Task<QuoteDto> Handle(GetQuoteQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<QuoteDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var quote = await quotes.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Quote), id);
        return await assembler.AssembleAsync(quote, cancellationToken).ConfigureAwait(false);
    }
}
