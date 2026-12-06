// <copyright file="ConvertQuoteToDeliveryNoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Handles <see cref="ConvertQuoteToDeliveryNoteCommand"/>: the quote must be convertible, the delivery note is created
/// by the delivery note slice through <see cref="IQuoteConversionGateway"/>.
/// </summary>
/// <param name="guard">The conversion guard.</param>
/// <param name="gateway">The gateway of the downstream documents.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ConvertQuoteToDeliveryNoteCommandHandler(QuoteConversionGuard guard, IQuoteConversionGateway gateway, IUnitOfWork unitOfWork)
    : IRequestHandler<ConvertQuoteToDeliveryNoteCommand, QuoteConversionOutcome>
{
    /// <inheritdoc/>
    public Task<QuoteConversionOutcome> Handle(ConvertQuoteToDeliveryNoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QuoteConversionOutcome> HandleCoreAsync(ConvertQuoteToDeliveryNoteCommand command, CancellationToken cancellationToken)
    {
        var (quote, items) = await guard.PrepareAsync(command.Id, cancellationToken).ConfigureAwait(false);
        var outcome = await gateway.CreateDeliveryNoteAsync(quote, items, command.Transport, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return outcome;
    }
}
