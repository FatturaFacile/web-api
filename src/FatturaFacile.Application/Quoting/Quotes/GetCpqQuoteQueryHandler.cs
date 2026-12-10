// <copyright file="GetCpqQuoteQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Domain.Quoting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quoting.Quotes;

/// <summary>
/// Handles <see cref="GetCpqQuoteQuery"/> (Laravel "GetQuoteDetailsHandler").
/// </summary>
/// <param name="quotes">The quotes.</param>
/// <param name="sections">The sections.</param>
/// <param name="lines">The lines.</param>
/// <param name="events">The audit events.</param>
/// <param name="envelopes">The signature envelopes.</param>
/// <param name="comments">The comments.</param>
public sealed class GetCpqQuoteQueryHandler(
    IRepository<CpqQuote> quotes,
    IRepository<CpqQuoteSection> sections,
    IRepository<CpqQuoteLine> lines,
    IRepository<CpqAuditEvent> events,
    IRepository<CpqSignatureEnvelope> envelopes,
    IRepository<CpqComment> comments) : IRequestHandler<GetCpqQuoteQuery, CpqQuoteDto>
{
    /// <inheritdoc/>
    public Task<CpqQuoteDto> Handle(GetCpqQuoteQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<CpqQuoteDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var quote = await quotes.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw QuotingErrors.Quote();
        return CpqQuotePresenter.Present(
            quote,
            await sections.ListAsync(s => s.QuoteId == id, cancellationToken).ConfigureAwait(false),
            await lines.ListAsync(l => l.QuoteId == id, cancellationToken).ConfigureAwait(false),
            await events.ListAsync(e => e.QuoteId == id, cancellationToken).ConfigureAwait(false),
            await envelopes.ListAsync(e => e.QuoteId == id, cancellationToken).ConfigureAwait(false),
            await comments.ListAsync(c => c.QuoteId == id, cancellationToken).ConfigureAwait(false));
    }
}
