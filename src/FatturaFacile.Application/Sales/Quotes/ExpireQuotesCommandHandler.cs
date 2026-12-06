// <copyright file="ExpireQuotesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Handles <see cref="ExpireQuotesCommand"/> (Laravel "QuoteLifecycleService::expireDue"): every draft, approved or sent
/// quote whose "valid_until" is before today, on the calendar of the company, becomes expired.
/// </summary>
/// <param name="quotes">The quote repository.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="events">The document timeline.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ExpireQuotesCommandHandler(
    IRepository<Quote> quotes,
    ITenantCalendar calendar,
    IDocumentEventRecorder events,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ExpireQuotesCommand, ExpireQuotesResult>
{
    /// <inheritdoc/>
    public Task<ExpireQuotesResult> Handle(ExpireQuotesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<ExpireQuotesResult> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var expirable = QuoteStatus.Expirable.ToArray();
        var due = await quotes.ListAsync(q => expirable.Contains(q.Status) && q.ValidUntil != null && q.ValidUntil < today, cancellationToken).ConfigureAwait(false);
        foreach (var quote in due)
        {
            quote.Expire();
            quotes.Update(quote);
            await events.RecordAsync(DocumentTypes.Quote, quote.Id, "expired", payload: null, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ExpireQuotesResult(due.Count);
    }
}
