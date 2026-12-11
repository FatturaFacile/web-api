// <copyright file="ListCustomerReturnsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.CustomerReturns;

/// <summary>
/// Handles <see cref="ListCustomerReturnsQuery"/> (Laravel "CustomerReturnController::index"): the returns by day of request.
/// </summary>
/// <param name="returns">The customer returns.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="assembler">The view builder.</param>
public sealed class ListCustomerReturnsQueryHandler(IRepository<CustomerReturn> returns, IGridQuery gridQuery, CustomerReturnAssembler assembler)
    : IRequestHandler<ListCustomerReturnsQuery, GridResult<CustomerReturnDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CustomerReturnDto>> Handle(ListCustomerReturnsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private IQueryable<CustomerReturn> Narrow(ListCustomerReturnsQuery request)
    {
        var source = returns.Query();
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var status = request.Status.Trim();
            source = source.Where(r => r.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(request.Channel))
        {
            var channel = request.Channel.Trim();
            source = source.Where(r => r.Channel == channel);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var needle = request.Search.Trim();
            source = source.Where(r => r.RmaNumber.Contains(needle));
        }

        return source;
    }

    private async Task<GridResult<CustomerReturnDto>> HandleCoreAsync(ListCustomerReturnsQuery request, CancellationToken cancellationToken)
    {
        var ordered = Narrow(request).OrderByDescending(r => r.RequestedOn).ThenByDescending(r => r.RmaNumber).ThenBy(r => r.Id);
        var result = await gridQuery.ExecuteAsync(ordered, CustomerReturnGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<CustomerReturnDto>(values);
        }

        var page = result.Page!;
        var built = await assembler.BuildAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<CustomerReturnDto>([.. built], page.Total, page.CurrentPage, page.PerPage));
    }
}
