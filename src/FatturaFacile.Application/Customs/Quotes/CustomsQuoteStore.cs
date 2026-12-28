// <copyright file="CustomsQuoteStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Customs.Quotes;

/// <summary>Finds and presents the quotes of the company.</summary>
/// <param name="quotes">The quotes.</param>
/// <param name="lines">The lines.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CustomsQuoteStore(IRepository<CustomsQuote> quotes, IRepository<CustomsQuoteLine> lines, IMapper mapper)
{
    /// <summary>Gets a tracked quote.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quote.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The quote does not exist in the company.</exception>
    public async Task<CustomsQuote> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await quotes.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { IsDeleted: false } found
            ? found
            : throw CustomsErrors.QuoteNotFound();

    /// <summary>Lists the quotes of a dossier with their lines, newest first.</summary>
    /// <param name="dossierId">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quotes.</returns>
    public async Task<IReadOnlyList<CustomsQuoteDto>> OfDossierAsync(Guid dossierId, CancellationToken cancellationToken)
    {
        var found = await quotes.ListAsync(q => q.DossierId == dossierId, cancellationToken).ConfigureAwait(false);
        var ids = found.Select(q => q.Id).ToList();
        var all = await lines.ListAsync(l => ids.Contains(l.QuoteId), cancellationToken).ConfigureAwait(false);
        var byQuote = all.ToLookup(l => l.QuoteId);
        return [.. found.OrderByDescending(q => q.CreatedAt).ThenByDescending(q => q.Id).Select(q => Present(q, byQuote[q.Id]))];
    }

    /// <summary>Presents a quote with its lines.</summary>
    /// <param name="quoteId">The quote.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines of the quote.</returns>
    public Task<IReadOnlyList<CustomsQuoteLine>> LinesAsync(Guid quoteId, CancellationToken cancellationToken) =>
        lines.ListAsync(l => l.QuoteId == quoteId, cancellationToken);

    /// <summary>Presents a quote.</summary>
    /// <param name="quote">The quote.</param>
    /// <param name="quoteLines">Its lines.</param>
    /// <returns>The presentation.</returns>
    public CustomsQuoteDto Present(CustomsQuote quote, IEnumerable<CustomsQuoteLine> quoteLines) =>
        mapper.Map<CustomsQuoteDto>(quote) with { Lines = [.. quoteLines.OrderBy(l => l.LineNumber).Select(mapper.Map<CustomsQuoteLineDto>)] };
}
