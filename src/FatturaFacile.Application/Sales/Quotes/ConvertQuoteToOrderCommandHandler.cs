// <copyright file="ConvertQuoteToOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Handles <see cref="ConvertQuoteToOrderCommand"/>: the quote must be convertible, the order is created by the sales
/// order slice through <see cref="IQuoteConversionGateway"/>.
/// </summary>
/// <param name="guard">The conversion guard.</param>
/// <param name="gateway">The gateway of the downstream documents.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ConvertQuoteToOrderCommandHandler(QuoteConversionGuard guard, IQuoteConversionGateway gateway, IUnitOfWork unitOfWork)
    : IRequestHandler<ConvertQuoteToOrderCommand, QuoteConversionOutcome>
{
    /// <inheritdoc/>
    public Task<QuoteConversionOutcome> Handle(ConvertQuoteToOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<QuoteConversionOutcome> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var (quote, items) = await guard.PrepareAsync(id, cancellationToken).ConfigureAwait(false);
        var outcome = await gateway.ConvertToOrderAsync(quote, items, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return outcome;
    }
}
