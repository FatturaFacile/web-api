// <copyright file="ListRebateSettlementsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Rebates.Settlements;

/// <summary>
/// Handles <see cref="ListRebateSettlementsQuery"/>.
/// </summary>
/// <param name="settlements">The settlements.</param>
/// <param name="agreements">The agreements.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListRebateSettlementsQueryHandler(IRepository<RebateSettlement> settlements, IRepository<RebateAgreement> agreements, IGridQuery gridQuery)
    : IRequestHandler<ListRebateSettlementsQuery, GridResult<RebateSettlementDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RebateSettlementDto>> Handle(ListRebateSettlementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<RebateSettlementDto>> HandleCoreAsync(ListRebateSettlementsQuery request, CancellationToken cancellationToken)
    {
        var query = settlements.Query();
        if (Guid.TryParse(request.AgreementId, out var agreementId))
        {
            query = query.Where(s => s.AgreementId == agreementId);
        }

        var source = query.OrderByDescending(s => s.SettledOn).ThenByDescending(s => s.CreatedAt).ThenBy(s => s.Id);
        var result = await gridQuery.ExecuteAsync(source, RebateSettlementGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<RebateSettlementDto>(values);
        }

        var page = result.Page!;
        var ids = page.Items.Select(s => s.AgreementId).Distinct().ToList();
        var owners = (await agreements.ListAsync(a => ids.Contains(a.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id);
        var items = page.Items.Select(s => RebatePresenter.Present(s, owners.GetValueOrDefault(s.AgreementId), accruals: null)).ToList();
        return GridResult.FromPage(new GridPagedResult<RebateSettlementDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
