// <copyright file="ListRebateAgreementsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Rebates.Agreements;

/// <summary>
/// Handles <see cref="ListRebateAgreementsQuery"/>.
/// </summary>
/// <param name="agreements">The agreements.</param>
/// <param name="reader">The agreement presenter.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListRebateAgreementsQueryHandler(IRepository<RebateAgreement> agreements, RebateAgreementReader reader, IGridQuery gridQuery)
    : IRequestHandler<ListRebateAgreementsQuery, GridResult<RebateAgreementDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RebateAgreementDto>> Handle(ListRebateAgreementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<RebateAgreement> Narrow(IQueryable<RebateAgreement> query, ListRebateAgreementsQuery request)
    {
        if (!string.IsNullOrEmpty(request.Direction))
        {
            var direction = request.Direction;
            query = query.Where(a => a.Direction == direction);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(a => a.Status == status);
        }

        if (Guid.TryParse(request.ContactId, out var contactId))
        {
            query = query.Where(a => a.ContactId == contactId);
        }

        if (!string.IsNullOrEmpty(request.Search))
        {
            var term = request.Search;
            query = query.Where(a => a.Code.Contains(term) || a.Name.Contains(term));
        }

        return query;
    }

    private async Task<GridResult<RebateAgreementDto>> HandleCoreAsync(ListRebateAgreementsQuery request, CancellationToken cancellationToken)
    {
        var source = Narrow(agreements.Query(), request).OrderByDescending(a => a.StartsOn).ThenBy(a => a.Code).ThenBy(a => a.Id);
        var result = await gridQuery.ExecuteAsync(source, RebateAgreementGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<RebateAgreementDto>(values);
        }

        var page = result.Page!;
        var items = await reader.PresentAsync([.. page.Items], withContributions: false, cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<RebateAgreementDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
