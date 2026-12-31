// <copyright file="ListQuotesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using AutoMapper.QueryableExtensions;
using FatturaFacile.Application.CustomFields;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.CustomFields;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Handles <see cref="ListQuotesQuery"/>: the rows carry the contact summary but no lines.
/// </summary>
/// <param name="quotes">The quote repository.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="customFields">The custom field filters.</param>
public sealed class ListQuotesQueryHandler(IRepository<Quote> quotes, IRepository<Contact> contacts, IGridQuery gridQuery, IMapper mapper, CustomFieldListSearch customFields)
    : IRequestHandler<ListQuotesQuery, GridResult<QuoteDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<QuoteDto>> Handle(ListQuotesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<QuoteDto>> HandleCoreAsync(ListQuotesQuery request, CancellationToken cancellationToken)
    {
        var query = quotes.Query();
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var status = request.Status.Trim();
            query = query.Where(q => q.Status == status);
        }

        var ordered = await customFields.ApplyAsync(CustomFieldEntities.Quote, query.OrderByDescending(q => q.Date).ThenByDescending(q => q.CreatedAt).ThenBy(q => q.Id), request.CustomFields, cancellationToken).ConfigureAwait(false);
        var result = await gridQuery.ExecuteAsync(
            ordered,
            QuoteListing.Columns,
            request.Grid,
            rows => rows.ProjectTo<QuoteDto>(mapper.ConfigurationProvider),
            cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return result;
        }

        var ids = page.Items.Select(q => q.ContactId).Distinct().ToList();
        var names = (await contacts.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.Id, QuoteAssembler.Summarize);
        return result.Map(quote => quote with { Contact = names.GetValueOrDefault(quote.ContactId) });
    }
}
