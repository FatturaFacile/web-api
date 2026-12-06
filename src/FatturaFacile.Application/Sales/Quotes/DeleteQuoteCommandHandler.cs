// <copyright file="DeleteQuoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Handles <see cref="DeleteQuoteCommand"/>: the quote is soft deleted.
/// </summary>
/// <param name="quotes">The quote repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteQuoteCommandHandler(IRepository<Quote> quotes, IUnitOfWork unitOfWork) : IRequestHandler<DeleteQuoteCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteQuoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var quote = await quotes.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Quote), id);
        QuoteLifecycleRules.AssertEditable(quote);
        quotes.Remove(quote);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
