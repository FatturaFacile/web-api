// <copyright file="SignQuoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Handles <see cref="SignQuoteCommand"/> (Laravel "SignQuote"): the signature is stored as sent, the quote becomes
/// accepted and the timeline records who signed.
/// </summary>
/// <param name="quotes">The quote repository.</param>
/// <param name="events">The document timeline.</param>
/// <param name="clock">The clock.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SignQuoteCommandHandler(
    IRepository<Quote> quotes,
    IDocumentEventRecorder events,
    IDateTimeProvider clock,
    QuoteAssembler assembler,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SignQuoteCommand, QuoteDto>
{
    /// <inheritdoc/>
    public Task<QuoteDto> Handle(SignQuoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QuoteDto> HandleCoreAsync(SignQuoteCommand command, CancellationToken cancellationToken)
    {
        var quote = await quotes.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Quote), command.Id);
        QuoteLifecycleRules.AssertSignable(quote);
        quote.Sign(command.SignedBy!, command.SignatureBase64!, clock.UtcNow);
        await events.RecordAsync(
            DocumentTypes.Quote,
            quote.Id,
            "signed",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["signed_by"] = quote.SignedBy },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(quote, cancellationToken).ConfigureAwait(false);
    }
}
