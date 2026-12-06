// <copyright file="SubmitQuoteForApprovalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Handles <see cref="SubmitQuoteForApprovalCommand"/>: the quote moves from draft to pending approval and the timeline
/// records it. The approval workflow engine is not ported, so the quote always waits for a manager (mode "manual", no
/// workflow instance).
/// </summary>
/// <param name="quotes">The quote repository.</param>
/// <param name="events">The document timeline.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SubmitQuoteForApprovalCommandHandler(
    IRepository<Quote> quotes,
    IDocumentEventRecorder events,
    QuoteAssembler assembler,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SubmitQuoteForApprovalCommand, QuoteApprovalSubmission>
{
    /// <inheritdoc/>
    public Task<QuoteApprovalSubmission> Handle(SubmitQuoteForApprovalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<QuoteApprovalSubmission> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var quote = await quotes.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Quote), id);
        QuoteLifecycleRules.AssertTransition(quote.Status, QuoteStatus.PendingApproval);
        quote.SubmitForApproval();
        await events.RecordAsync(DocumentTypes.Quote, quote.Id, "submitted_for_approval", payload: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var dto = await assembler.AssembleAsync(quote, cancellationToken).ConfigureAwait(false);
        return new QuoteApprovalSubmission(dto, QuoteApprovalSubmission.ManualMode, WorkflowInstanceId: null);
    }
}
