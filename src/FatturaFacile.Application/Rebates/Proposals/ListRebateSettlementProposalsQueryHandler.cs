// <copyright file="ListRebateSettlementProposalsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Application.Rebates.Settlements;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Rebates.Proposals;

/// <summary>
/// Handles <see cref="ListRebateSettlementProposalsQuery"/>: the settlements that have an execution mode, with their agreement in brief and
/// their breakdown.
/// </summary>
/// <param name="settlements">The settlements.</param>
/// <param name="agreements">The agreements.</param>
/// <param name="lines">The rows of the settlements.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListRebateSettlementProposalsQueryHandler(
    IRepository<RebateSettlement> settlements,
    IRepository<RebateAgreement> agreements,
    IRepository<RebateSettlementLine> lines,
    IGridQuery gridQuery) : IRequestHandler<ListRebateSettlementProposalsQuery, GridResult<RebateSettlementDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RebateSettlementDto>> Handle(ListRebateSettlementProposalsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<RebateSettlementDto>> HandleCoreAsync(ListRebateSettlementProposalsQuery request, CancellationToken cancellationToken)
    {
        var query = settlements.Query().Where(s => s.ExecutionMode != null);
        if (Guid.TryParse(request.AgreementId, out var agreementId))
        {
            query = query.Where(s => s.AgreementId == agreementId);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(s => s.Status == status);
        }

        var source = query.OrderByDescending(s => s.CreatedAt).ThenBy(s => s.Id);
        var result = await gridQuery.ExecuteAsync(source, RebateSettlementGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<RebateSettlementDto>(values);
        }

        var page = result.Page!;
        var agreementIds = page.Items.Select(s => s.AgreementId).Distinct().ToList();
        var settlementIds = page.Items.Select(s => s.Id).ToList();
        var owners = (await agreements.ListAsync(a => agreementIds.Contains(a.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id);
        var rows = (await lines.ListAsync(l => settlementIds.Contains(l.SettlementId), cancellationToken).ConfigureAwait(false)).ToLookup(l => l.SettlementId);
        var items = page.Items.Select(s => RebatePresenter.Present(s, owners.GetValueOrDefault(s.AgreementId), accruals: null, rows[s.Id])).ToList();
        return GridResult.FromPage(new GridPagedResult<RebateSettlementDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
