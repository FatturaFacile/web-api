// <copyright file="RejectQuoteApprovalCommandHandler.cs" company="Fattura Facile">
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
/// Handles <see cref="RejectQuoteApprovalCommand"/>: the level and every other pending level are rejected with the reason and
/// the quote becomes rejected.
/// </summary>
/// <param name="quotes">The quotes.</param>
/// <param name="gate">The role rules.</param>
/// <param name="ladder">The approval ladder.</param>
/// <param name="events">The document events.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RejectQuoteApprovalCommandHandler(
    IRepository<Quote> quotes,
    QuoteRoleGate gate,
    QuoteApprovalLadder ladder,
    IDocumentEventRecorder events,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RejectQuoteApprovalCommand, QuoteApprovalRequestDto>
{
    /// <inheritdoc />
    public Task<QuoteApprovalRequestDto> Handle(RejectQuoteApprovalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QuoteApprovalRequestDto> HandleCoreAsync(RejectQuoteApprovalCommand command, CancellationToken cancellationToken)
    {
        var quote = await quotes.GetByIdAsync(command.QuoteId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Quote), command.QuoteId);
        var role = await gate.EnsureApproverAsync(cancellationToken).ConfigureAwait(false);
        var step = await ladder.NextAsync(quote.Id, role, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        step.Current.Reject(currentUser.UserId, now, command.RejectionReason);
        foreach (var other in step.Remaining)
        {
            other.Reject(currentUser.UserId, now, command.RejectionReason);
        }

        quote.Reject(reason: null);
        await events.RecordAsync(
            DocumentTypes.Quote,
            quote.Id,
            "rejected",
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["level"] = step.Current.Level,
                ["rejected_by"] = currentUser.UserId,
                ["reason"] = command.RejectionReason,
                ["triggers"] = QuoteApprovalTriggers.Parse(step.Current.Triggers),
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return QuoteApprovalRequestDto.From(step.Current);
    }
}
