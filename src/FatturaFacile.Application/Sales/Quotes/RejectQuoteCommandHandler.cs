// <copyright file="RejectQuoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Handles <see cref="RejectQuoteCommand"/> (Laravel "SalesQuoteService::rejectWithoutWorkflow"): only the sales managers
/// decide, only a quote pending approval can be rejected (422 on "status"), the reason is appended to the notes and the
/// timeline records the decision.
/// </summary>
/// <param name="quotes">The quote repository.</param>
/// <param name="guard">The sales manager guard.</param>
/// <param name="events">The document timeline.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RejectQuoteCommandHandler(
    IRepository<Quote> quotes,
    SalesManagerGuard guard,
    IDocumentEventRecorder events,
    QuoteAssembler assembler,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RejectQuoteCommand, QuoteDto>
{
    /// <inheritdoc/>
    public Task<QuoteDto> Handle(RejectQuoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QuoteDto> HandleCoreAsync(RejectQuoteCommand command, CancellationToken cancellationToken)
    {
        var quote = await quotes.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Quote), command.Id);
        await guard.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        QuoteLifecycleRules.AssertPendingApproval(quote);
        quote.Reject(command.Reason);
        await events.RecordAsync(
            DocumentTypes.Quote,
            quote.Id,
            "rejected",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["reason"] = command.Reason },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(quote, cancellationToken).ConfigureAwait(false);
    }
}
