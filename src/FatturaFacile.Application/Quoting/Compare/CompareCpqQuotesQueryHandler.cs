// <copyright file="CompareCpqQuotesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Application.Quoting.Snapshots;
using FatturaFacile.Domain.Quoting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quoting.Compare;

/// <summary>
/// Handles <see cref="CompareCpqQuotesQuery"/> (Laravel "CompareQuoteRevisionsHandler"): a frozen revision is compared by its
/// snapshot, a draft by its current rows; revisions of different quotes answer 422.
/// </summary>
/// <param name="quotes">The quotes.</param>
/// <param name="sections">The sections.</param>
/// <param name="lines">The lines.</param>
public sealed class CompareCpqQuotesQueryHandler(IRepository<CpqQuote> quotes, IRepository<CpqQuoteSection> sections, IRepository<CpqQuoteLine> lines) : IRequestHandler<CompareCpqQuotesQuery, CpqComparisonDto>
{
    /// <inheritdoc/>
    public Task<CpqComparisonDto> Handle(CompareCpqQuotesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CpqComparisonDto> HandleCoreAsync(CompareCpqQuotesQuery request, CancellationToken cancellationToken)
    {
        var from = await quotes.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw QuotingErrors.Quote();
        var to = await quotes.GetByIdAsync(request.OtherId, cancellationToken).ConfigureAwait(false) ?? throw QuotingErrors.Quote();
        if ((from.RootQuoteId ?? from.Id) != (to.RootQuoteId ?? to.Id))
        {
            throw QuotingErrors.DifferentChains();
        }

        var fromSnapshot = await SnapshotOfAsync(from, cancellationToken).ConfigureAwait(false);
        var toSnapshot = await SnapshotOfAsync(to, cancellationToken).ConfigureAwait(false);
        return QuoteRevisionDiffer.Diff(from.QuoteNumber, fromSnapshot, to.QuoteNumber, toSnapshot);
    }

    private async Task<QuoteSnapshot> SnapshotOfAsync(CpqQuote quote, CancellationToken cancellationToken)
    {
        if (quote.FrozenSnapshot is { } frozen)
        {
            return QuoteJson.ReadSnapshot(frozen);
        }

        var quoteSections = await sections.ListAsync(s => s.QuoteId == quote.Id, cancellationToken).ConfigureAwait(false);
        var quoteLines = await lines.ListAsync(l => l.QuoteId == quote.Id, cancellationToken).ConfigureAwait(false);
        return QuoteSnapshotBuilder.Build(quote, quoteSections, quoteLines);
    }
}
