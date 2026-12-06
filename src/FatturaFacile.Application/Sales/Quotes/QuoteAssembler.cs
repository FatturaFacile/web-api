// <copyright file="QuoteAssembler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Builds the <see cref="QuoteDto"/> of a quote with its contact summary and its lines (Laravel "QuoteResource" with the
/// "contact" and "items" relations loaded).
/// </summary>
/// <param name="lines">The line store.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="visibility">The cost visibility rule.</param>
/// <param name="mapper">The mapper.</param>
public sealed class QuoteAssembler(QuoteLineStore lines, IRepository<Contact> contacts, QuoteCostVisibility visibility, IMapper mapper)
{
    /// <summary>
    /// Creates the summary of a customer.
    /// </summary>
    /// <param name="contact">The contact, or <see langword="null"/> when it is not visible.</param>
    /// <returns>The summary, or <see langword="null"/>.</returns>
    public static QuoteContactDto? Summarize(Contact? contact) => contact is null ? null : new QuoteContactDto(contact.Id, contact.DisplayName);

    /// <summary>
    /// Loads the contact and the lines of a quote and assembles its DTO.
    /// </summary>
    /// <param name="quote">The quote.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quote with its contact and lines.</returns>
    public Task<QuoteDto> AssembleAsync(Quote quote, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(quote);
        return AssembleCoreAsync(quote, cancellationToken);
    }

    /// <summary>
    /// Assembles the DTO of a quote from already loaded parts.
    /// </summary>
    /// <param name="quote">The quote.</param>
    /// <param name="rows">The lines, in order.</param>
    /// <param name="contact">The contact, when visible.</param>
    /// <param name="showCost">Whether the caller sees costs and margins.</param>
    /// <returns>The quote with its contact and lines.</returns>
    public QuoteDto Assemble(Quote quote, IEnumerable<QuoteItem> rows, Contact? contact, bool showCost)
    {
        ArgumentNullException.ThrowIfNull(quote);
        ArgumentNullException.ThrowIfNull(rows);
        var items = rows.Select(row => Present(mapper.Map<QuoteItemDto>(row), showCost)).ToList();
        return mapper.Map<QuoteDto>(quote) with { Contact = Summarize(contact), Items = items };
    }

    private static QuoteItemDto Present(QuoteItemDto item, bool showCost) =>
        showCost
            ? item
            : item with
            {
                CostPrice = null,
                LaborCost = null,
                MarginPercentage = null,
                ConfigurationSnapshot = ConfigurationSnapshots.Redact(item.ConfigurationSnapshot),
            };

    private async Task<QuoteDto> AssembleCoreAsync(Quote quote, CancellationToken cancellationToken)
    {
        var rows = await lines.ListAsync(quote.Id, cancellationToken).ConfigureAwait(false);
        var contact = await contacts.GetByIdAsync(quote.ContactId, cancellationToken).ConfigureAwait(false);
        var showCost = await visibility.CanViewCostAsync(cancellationToken).ConfigureAwait(false);
        return Assemble(quote, rows, contact, showCost);
    }
}
