// <copyright file="QuoteConversionGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Loads a quote for a conversion and checks that it may be converted: it must exist (404), be able to become accepted
/// (not pending approval, rejected, expired or superseded) and, unless already accepted, still be within its validity
/// date (both 422).
/// </summary>
/// <param name="quotes">The quote repository.</param>
/// <param name="lines">The line store.</param>
/// <param name="rules">The lifecycle rules.</param>
public sealed class QuoteConversionGuard(IRepository<Quote> quotes, QuoteLineStore lines, QuoteLifecycleRules rules)
{
    /// <summary>
    /// Loads the quote and its lines and checks that the quote is convertible.
    /// </summary>
    /// <param name="id">The quote identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked quote and its lines.</returns>
    /// <exception cref="EntityNotFoundException">The quote does not exist.</exception>
    public async Task<(Quote Quote, IReadOnlyList<QuoteItem> Items)> PrepareAsync(Guid id, CancellationToken cancellationToken)
    {
        var quote = await quotes.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Quote), id);
        QuoteLifecycleRules.AssertConvertible(quote);
        await rules.AssertWithinValidityAsync(quote, cancellationToken).ConfigureAwait(false);
        var items = await lines.ListAsync(id, cancellationToken).ConfigureAwait(false);
        return (quote, items);
    }
}
