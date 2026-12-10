// <copyright file="AcceptQuoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Pricing.Margin;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Pricing;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Handles <see cref="AcceptQuoteCommand"/> (Laravel "SalesQuoteService::acceptQuote"): the state machine must allow the
/// move to accepted (422 on "status"), the quote must be within its validity (422 on "quote"), the signature time is set
/// when absent and the timeline records the acceptance. A line below the margin policy blocks the acceptance unless a
/// supervisor approved the quote (422 "margin_override_required").
/// </summary>
/// <param name="quotes">The quote repository.</param>
/// <param name="rules">The lifecycle rules.</param>
/// <param name="margins">The margin documents.</param>
/// <param name="guardrail">The margin guardrail.</param>
/// <param name="events">The document timeline.</param>
/// <param name="clock">The clock.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AcceptQuoteCommandHandler(
    IRepository<Quote> quotes,
    QuoteLifecycleRules rules,
    MarginDocumentLoader margins,
    MarginGuardrail guardrail,
    IDocumentEventRecorder events,
    IDateTimeProvider clock,
    QuoteAssembler assembler,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AcceptQuoteCommand, QuoteDto>
{
    /// <inheritdoc/>
    public Task<QuoteDto> Handle(AcceptQuoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<QuoteDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var quote = await quotes.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Quote), id);
        QuoteLifecycleRules.AssertTransition(quote.Status, QuoteStatus.Accepted);
        await rules.AssertWithinValidityAsync(quote, cancellationToken).ConfigureAwait(false);
        var marginDocument = await margins.LoadAsync(MarginDocumentTypes.SalesQuote, quote.Id, cancellationToken).ConfigureAwait(false);
        if (marginDocument is not null)
        {
            await guardrail.AssertDocumentAllowedAsync(MarginDocumentTypes.SalesQuote, marginDocument, cancellationToken).ConfigureAwait(false);
        }

        quote.Accept(clock.UtcNow);
        await events.RecordAsync(DocumentTypes.Quote, quote.Id, "accepted", payload: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(quote, cancellationToken).ConfigureAwait(false);
    }
}
