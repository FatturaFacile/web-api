// <copyright file="ListRmasQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Returns.Summary;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// Handles <see cref="ListRmasQuery"/>: the returns of the company, the latest request first.
/// </summary>
/// <param name="rmas">The return authorisations.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="assembler">The assembler of the views.</param>
public sealed class ListRmasQueryHandler(IRepository<Rma> rmas, IGridQuery gridQuery, RmaAssembler assembler)
    : IRequestHandler<ListRmasQuery, GridResult<RmaDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RmaDto>> Handle(ListRmasQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private IQueryable<Rma> Narrow(ListRmasQuery request)
    {
        var source = rmas.Query();
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var status = request.Status.Trim();
            source = source.Where(r => r.Status == status);
        }

        if (Guid.TryParse(request.ContactId, out var contactId))
        {
            source = source.Where(r => r.ContactId == contactId);
        }

        if (!string.IsNullOrWhiteSpace(request.ReasonCode))
        {
            var reason = request.ReasonCode.Trim();
            source = source.Where(r => r.ReasonCode == reason);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var needle = request.Search.Trim();
            source = source.Where(r => r.RmaNumber.Contains(needle));
        }

        if (GetReturnsSummaryQueryValidator.TryRead(request.From, out var from))
        {
            source = source.Where(r => r.RequestedOn >= from);
        }

        if (GetReturnsSummaryQueryValidator.TryRead(request.To, out var to))
        {
            source = source.Where(r => r.RequestedOn <= to);
        }

        return source;
    }

    private async Task<GridResult<RmaDto>> HandleCoreAsync(ListRmasQuery request, CancellationToken cancellationToken)
    {
        var ordered = Narrow(request).OrderByDescending(r => r.RequestedOn).ThenByDescending(r => r.RmaNumber).ThenBy(r => r.Id);
        var result = await gridQuery.ExecuteAsync(ordered, RmaGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<RmaDto>(values);
        }

        var page = result.Page!;
        var built = await assembler.BuildAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<RmaDto>([.. built], page.Total, page.CurrentPage, page.PerPage));
    }
}
