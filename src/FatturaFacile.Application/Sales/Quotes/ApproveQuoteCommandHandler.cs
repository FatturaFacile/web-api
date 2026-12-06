// <copyright file="ApproveQuoteCommandHandler.cs" company="Fattura Facile">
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
/// Handles <see cref="ApproveQuoteCommand"/> (Laravel "SalesQuoteService::approveWithoutWorkflow"): only the sales managers
/// decide, only a quote pending approval can be approved (422 on "status"), the approver and the time are stored and the
/// timeline records the decision. The margin guardrail of the pricing module is not ported.
/// </summary>
/// <param name="quotes">The quote repository.</param>
/// <param name="guard">The sales manager guard.</param>
/// <param name="events">The document timeline.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="clock">The clock.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ApproveQuoteCommandHandler(
    IRepository<Quote> quotes,
    SalesManagerGuard guard,
    IDocumentEventRecorder events,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    QuoteAssembler assembler,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ApproveQuoteCommand, QuoteDto>
{
    /// <inheritdoc/>
    public Task<QuoteDto> Handle(ApproveQuoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<QuoteDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var quote = await quotes.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Quote), id);
        await guard.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        QuoteLifecycleRules.AssertPendingApproval(quote);
        quote.Approve(currentUser.UserId, clock.UtcNow);
        await events.RecordAsync(
            DocumentTypes.Quote,
            quote.Id,
            "approved",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["approved_by"] = quote.ApprovedBy },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(quote, cancellationToken).ConfigureAwait(false);
    }
}
