// <copyright file="ApproveQuoteApprovalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Handles <see cref="ApproveQuoteApprovalCommand"/>: the level is approved and, when no level is left, the quote is approved.
/// </summary>
/// <param name="quotes">The quotes.</param>
/// <param name="gate">The role rules.</param>
/// <param name="ladder">The approval ladder.</param>
/// <param name="events">The document events.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ApproveQuoteApprovalCommandHandler(
    IRepository<Quote> quotes,
    QuoteRoleGate gate,
    QuoteApprovalLadder ladder,
    IDocumentEventRecorder events,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ApproveQuoteApprovalCommand, QuoteApprovalRequestDto>
{
    /// <inheritdoc />
    public Task<QuoteApprovalRequestDto> Handle(ApproveQuoteApprovalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.QuoteId, cancellationToken);
    }

    private async Task<QuoteApprovalRequestDto> HandleCoreAsync(Guid quoteId, CancellationToken cancellationToken)
    {
        var quote = await quotes.GetByIdAsync(quoteId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Quote), quoteId);
        var role = await gate.EnsureApproverAsync(cancellationToken).ConfigureAwait(false);
        var step = await ladder.NextAsync(quote.Id, role, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        step.Current.Approve(currentUser.UserId, now);
        await events.RecordAsync(
            DocumentTypes.Quote,
            quote.Id,
            "approval_level_approved",
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["level"] = step.Current.Level,
                ["approved_by"] = currentUser.UserId,
                ["triggers"] = QuoteApprovalTriggers.Parse(step.Current.Triggers),
            },
            cancellationToken).ConfigureAwait(false);
        if (step.Remaining.Count == 0)
        {
            quote.Approve(currentUser.UserId, now);
            await events.RecordAsync(
                DocumentTypes.Quote,
                quote.Id,
                "approved",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["approved_by"] = currentUser.UserId },
                cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return QuoteApprovalRequestDto.From(step.Current);
    }
}
