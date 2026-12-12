// <copyright file="ListPagoPaNoticesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.PagoPa;

/// <summary>
/// Handles <see cref="ListPagoPaNoticesQuery"/>.
/// </summary>
/// <param name="notices">The notices.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListPagoPaNoticesQueryHandler(IRepository<PagoPaPaymentNotice> notices, IGridQuery gridQuery)
    : IRequestHandler<ListPagoPaNoticesQuery, GridResult<PagoPaNoticeDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PagoPaNoticeDto>> Handle(ListPagoPaNoticesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PagoPaNoticeDto>> HandleCoreAsync(ListPagoPaNoticesQuery request, CancellationToken cancellationToken)
    {
        var status = request.Status;
        var filtered = string.IsNullOrEmpty(status) ? notices.Query() : notices.Query().Where(n => n.Status == status);
        var source = filtered.OrderByDescending(n => n.CreatedAt).ThenByDescending(n => n.Id);
        var result = await gridQuery.ExecuteAsync(source, PagoPaNoticeGridColumns.Notices, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<PagoPaNoticeDto>(values);
        }

        var page = result.Page!;
        var items = page.Items.Select(PagoPaNoticePresenter.Present).ToList();
        return GridResult.FromPage(new GridPagedResult<PagoPaNoticeDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
