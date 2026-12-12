// <copyright file="ListPaymentProposalsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.PaymentProposals;

/// <summary>
/// Handles <see cref="ListPaymentProposalsQuery"/>: the proposals, the latest first, without their invoices.
/// </summary>
/// <param name="proposals">The payment proposals.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListPaymentProposalsQueryHandler(IRepository<PaymentProposal> proposals, IGridQuery gridQuery)
    : IRequestHandler<ListPaymentProposalsQuery, GridResult<PaymentProposalDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PaymentProposalDto>> Handle(ListPaymentProposalsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PaymentProposalDto>> HandleCoreAsync(ListPaymentProposalsQuery request, CancellationToken cancellationToken)
    {
        var query = proposals.Query();
        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(p => p.Status == status);
        }

        var source = query.OrderByDescending(p => p.CreatedAt).ThenBy(p => p.Id);
        var result = await gridQuery.ExecuteAsync(source, PaymentProposalGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<PaymentProposalDto>(values);
        }

        var page = result.Page!;
        var items = page.Items.Select(p => PaymentProposalPresenter.Present(p, lines: null)).ToList();
        return GridResult.FromPage(new GridPagedResult<PaymentProposalDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
