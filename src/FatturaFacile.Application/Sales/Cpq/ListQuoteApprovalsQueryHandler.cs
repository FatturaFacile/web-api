// <copyright file="ListQuoteApprovalsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Handles <see cref="ListQuoteApprovalsQuery"/>: the cost and margin figures are left out for the roles that do not see costs.
/// </summary>
/// <param name="quotes">The quotes.</param>
/// <param name="requests">The approval requests.</param>
/// <param name="evaluator">The approval evaluator.</param>
/// <param name="visibility">The cost visibility rule.</param>
public sealed class ListQuoteApprovalsQueryHandler(
    IRepository<Quote> quotes,
    IRepository<QuoteApprovalRequest> requests,
    QuoteApprovalEvaluator evaluator,
    QuoteCostVisibility visibility)
    : IRequestHandler<ListQuoteApprovalsQuery, QuoteApprovalsDto>
{
    /// <inheritdoc />
    public Task<QuoteApprovalsDto> Handle(ListQuoteApprovalsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.QuoteId, cancellationToken);
    }

    private async Task<QuoteApprovalsDto> HandleCoreAsync(Guid quoteId, CancellationToken cancellationToken)
    {
        var quote = await quotes.GetByIdAsync(quoteId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Quote), quoteId);
        var evaluation = await evaluator.EvaluateAsync(quote, cancellationToken).ConfigureAwait(false);
        var cleared = await evaluator.IsClearedAsync(quote, cancellationToken).ConfigureAwait(false);
        var showCost = await visibility.CanViewCostAsync(cancellationToken).ConfigureAwait(false);
        var rows = await requests.ListAsync(r => r.QuoteId == quote.Id, cancellationToken).ConfigureAwait(false);
        return new QuoteApprovalsDto(
            new QuoteApprovalEvaluationDto(evaluation.RequiredLevel, evaluation.Breaches, showCost ? evaluation.Figures : null),
            cleared,
            [.. rows.OrderBy(r => r.Level).Select(QuoteApprovalRequestDto.From)]);
    }
}
