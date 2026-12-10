// <copyright file="SubmitQuoteApprovalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Handles <see cref="SubmitQuoteApprovalCommand"/>: the pending requests of an earlier submission are replaced by one request
/// per level up to the highest level breached, and the quote moves to pending approval.
/// </summary>
/// <param name="quotes">The quotes.</param>
/// <param name="requests">The approval requests.</param>
/// <param name="tiers">The approval tiers.</param>
/// <param name="evaluator">The approval evaluator.</param>
/// <param name="events">The document events.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SubmitQuoteApprovalCommandHandler(
    IRepository<Quote> quotes,
    IRepository<QuoteApprovalRequest> requests,
    IRepository<QuoteApprovalTier> tiers,
    QuoteApprovalEvaluator evaluator,
    IDocumentEventRecorder events,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SubmitQuoteApprovalCommand, IReadOnlyList<QuoteApprovalRequestDto>>
{
    /// <inheritdoc />
    public Task<IReadOnlyList<QuoteApprovalRequestDto>> Handle(SubmitQuoteApprovalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.QuoteId, cancellationToken);
    }

    private async Task<IReadOnlyList<QuoteApprovalRequestDto>> HandleCoreAsync(Guid quoteId, CancellationToken cancellationToken)
    {
        var quote = await quotes.GetByIdAsync(quoteId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Quote), quoteId);
        QuoteRoleGate.EnsureUpdatable(quote);
        var evaluation = await evaluator.EvaluateAsync(quote, cancellationToken).ConfigureAwait(false);
        if (evaluation.RequiredLevel == 0)
        {
            return [];
        }

        if (!QuoteStatus.Machine.Allows(quote.Status, QuoteStatus.PendingApproval))
        {
            throw RequestValidationException.ForField("status", "The quote cannot be submitted for approval from its status.");
        }

        var stored = await requests.ListAsync(r => r.QuoteId == quote.Id, cancellationToken).ConfigureAwait(false);
        foreach (var stale in stored.Where(r => string.Equals(r.Status, QuoteApprovalStatuses.Pending, StringComparison.Ordinal)))
        {
            requests.Remove(stale);
        }

        var active = await tiers.ListAsync(t => t.IsActive, cancellationToken).ConfigureAwait(false);
        var opened = new List<QuoteApprovalRequest>();
        foreach (var tier in active.Where(t => t.Level <= evaluation.RequiredLevel).OrderBy(t => t.Level))
        {
            var triggers = evaluation.Breaches.FirstOrDefault(b => b.Level == tier.Level)?.Triggers ?? [];
            var level = new QuoteApprovalRequest(quote.Id, tier.Level, tier.ApproverRole);
            level.AssignTenant(quote.TenantId);
            level.Open(currentUser.UserId, QuoteApprovalTriggers.Serialize(triggers));
            await requests.AddAsync(level, cancellationToken).ConfigureAwait(false);
            opened.Add(level);
        }

        quote.SubmitForApproval();
        await events.RecordAsync(
            DocumentTypes.Quote,
            quote.Id,
            "approval_requested",
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["levels"] = opened.ConvertAll(r => r.Level),
                ["required_level"] = evaluation.RequiredLevel,
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return [.. opened.Select(QuoteApprovalRequestDto.From)];
    }
}
