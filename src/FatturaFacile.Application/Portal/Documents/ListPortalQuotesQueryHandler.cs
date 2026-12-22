// <copyright file="ListPortalQuotesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Handles <see cref="ListPortalQuotesQuery"/>.
/// </summary>
/// <param name="tokenService">The portal token service.</param>
/// <param name="quotes">The quote repository.</param>
/// <param name="quoteItems">The quote line repository.</param>
/// <param name="gridQuery">The grid query engine.</param>
public sealed class ListPortalQuotesQueryHandler(
    PortalTokenService tokenService,
    IRepository<Quote> quotes,
    IRepository<QuoteItem> quoteItems,
    IGridQuery gridQuery)
    : IRequestHandler<ListPortalQuotesQuery, GridResult<PortalQuoteDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PortalQuoteDto>> Handle(ListPortalQuotesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PortalQuoteDto>> HandleCoreAsync(ListPortalQuotesQuery request, CancellationToken cancellationToken)
    {
        var session = await tokenService.ResolveTokenAsync(request.BearerToken, PortalAccessToken.SessionTokenType, cancellationToken).ConfigureAwait(false);

        var query = quotes.Query()
            .Where(q => q.ContactId == session.ContactId && q.Status != QuoteStatus.Draft)
            .OrderByDescending(q => q.Date)
            .ThenByDescending(q => q.CreatedAt)
            .ThenBy(q => q.Id);

        var result = await gridQuery.ExecuteAsync(
            query,
            PortalQuoteListing.Columns,
            request.Grid,
            rows => rows.Select(q => new PortalQuoteDto(
                q.Id,
                q.QuoteNumber,
                q.Date,
                q.ValidUntil,
                q.Currency,
                q.TotalNet,
                q.TotalTax,
                q.TotalGross,
                q.Status,
                q.Status == QuoteStatus.Accepted || q.SignedAt != null,
                q.Status == QuoteStatus.Rejected,
                q.SignedBy,
                q.SignedAt,
                q.Notes,
                q.CustomText,
                Items: null)),
            cancellationToken).ConfigureAwait(false);

        if (result.Page is not { } page || page.Items.Count == 0)
        {
            return result;
        }

        var quoteIds = page.Items.Select(q => q.Id).ToList();
        var items = await quoteItems.ListAsync(item => quoteIds.Contains(item.QuoteId), cancellationToken).ConfigureAwait(false);
        var byQuote = items
            .GroupBy(item => item.QuoteId)
            .ToDictionary(
                g => g.Key,
                IReadOnlyList<PortalQuoteItemDto> (g) => [.. g.OrderBy(x => x.Position).Select(PortalQuoteMapper.ToItemDto)]);

        return result.Map(dto => dto with
        {
            Items = byQuote.GetValueOrDefault(dto.Id, []),
        });
    }
}
