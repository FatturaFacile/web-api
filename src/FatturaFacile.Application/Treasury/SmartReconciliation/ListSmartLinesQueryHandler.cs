// <copyright file="ListSmartLinesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>Lists the lines with their pending proposals, or the applied one of reconciled lines, the latest first.</summary>
/// <param name="data">The repositories.</param>
/// <param name="gridQuery">The grid executor.</param>
public sealed class ListSmartLinesQueryHandler(SmartRepositories data, IGridQuery gridQuery) : IRequestHandler<ListSmartLinesQuery, GridResult<SmartLineDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<SmartLineDto>> Handle(ListSmartLinesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private IQueryable<BankStatementLine> Filtered(ListSmartLinesQuery request)
    {
        var source = data.Lines.Query();
        var status = request.Status ?? "open";
        if (!string.Equals(status, "all", StringComparison.Ordinal))
        {
            var reconciled = string.Equals(status, "reconciled", StringComparison.Ordinal);
            source = source.Where(l => l.Reconciled == reconciled);
        }

        if (request.Direction is { } direction)
        {
            source = source.Where(l => l.Direction == direction);
        }

        if (request.StatementId is { } statement)
        {
            source = source.Where(l => l.BankStatementId == statement);
        }

        if (request.MinConfidence is { } minimum)
        {
            var confident = data.Proposals.Query().Where(p => p.Status == ReconciliationProposalStatuses.Pending && p.Confidence >= minimum);
            source = source.Where(l => confident.Any(p => p.BankStatementLineId == l.Id));
        }

        if (request.WithProposals)
        {
            var pending = data.Proposals.Query().Where(p => p.Status == ReconciliationProposalStatuses.Pending);
            source = source.Where(l => pending.Any(p => p.BankStatementLineId == l.Id));
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
#pragma warning disable CA1304, CA1311, CA1862, MA0011, S1449 // Translated to SQL: the database folds the case.
            var term = request.Search.Trim().ToLower();
            source = source.Where(l => (l.Description + " " + l.CounterpartName + " " + l.Reference + " " + l.QrReference).ToLower().Contains(term));
#pragma warning restore CA1304, CA1311, CA1862, MA0011, S1449
        }

        return source.OrderByDescending(l => l.BookingDate).ThenBy(l => l.LineNumber).ThenBy(l => l.Id);
    }

    private async Task<GridResult<SmartLineDto>> HandleCoreAsync(ListSmartLinesQuery request, CancellationToken cancellationToken)
    {
        var result = await gridQuery.ExecuteAsync(Filtered(request), SmartLineGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<SmartLineDto>(values);
        }

        var page = result.Page!;
        var ids = page.Items.Select(l => l.Id).ToList();
        var proposals = (await data.Proposals.ListAsync(
                p => ids.Contains(p.BankStatementLineId) && (p.Status == ReconciliationProposalStatuses.Pending || p.Status == ReconciliationProposalStatuses.Applied),
                cancellationToken).ConfigureAwait(false))
            .ToLookup(p => p.BankStatementLineId);
        var items = page.Items.Select(l => SmartPresenter.Present(l, proposals[l.Id])).ToList();
        return GridResult.FromPage(new GridPagedResult<SmartLineDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
