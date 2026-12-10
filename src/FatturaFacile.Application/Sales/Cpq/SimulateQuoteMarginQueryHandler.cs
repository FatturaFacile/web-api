// <copyright file="SimulateQuoteMarginQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Handles <see cref="SimulateQuoteMarginQuery"/>: nothing is stored.
/// </summary>
/// <param name="quotes">The quotes.</param>
/// <param name="lines">The quote lines.</param>
/// <param name="visibility">The cost visibility rule.</param>
public sealed class SimulateQuoteMarginQueryHandler(IRepository<Quote> quotes, QuoteLineStore lines, QuoteCostVisibility visibility)
    : IRequestHandler<SimulateQuoteMarginQuery, QuoteSimulationDto>
{
    /// <inheritdoc />
    public Task<QuoteSimulationDto> Handle(SimulateQuoteMarginQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QuoteSimulationDto> HandleCoreAsync(SimulateQuoteMarginQuery query, CancellationToken cancellationToken)
    {
        var quote = await quotes.GetByIdAsync(query.QuoteId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Quote), query.QuoteId);
        await visibility.EnsureCanViewCostAsync(cancellationToken).ConfigureAwait(false);
        var items = await lines.ListAsync(quote.Id, cancellationToken).ConfigureAwait(false);
        return QuoteMarginSimulator.Simulate(
            QuoteMarginLines.From(items, query.CostExchangeRate),
            query.Mode!,
            query.Value ?? 0m,
            query.SurchargeAmount ?? 0m,
            query.SetupCost ?? 0m);
    }
}
