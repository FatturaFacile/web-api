// <copyright file="ListCreditLinesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CollectionRemittances.CreditLines;

/// <summary>Handles <see cref="ListCreditLinesQuery"/>.</summary>
/// <param name="lines">The credit lines.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCreditLinesQueryHandler(IRepository<BankCreditLine> lines, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListCreditLinesQuery, GridResult<CreditLineDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CreditLineDto>> Handle(ListCreditLinesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CreditLineDto>> HandleCoreAsync(ListCreditLinesQuery request, CancellationToken cancellationToken)
    {
        var query = lines.Query();
        if (request.BankAccountId is { Length: > 0 })
        {
            // A filter value that is not an identifier matches nothing.
            var account = Guid.TryParse(request.BankAccountId, out var parsed) ? parsed : Guid.Empty;
            query = query.Where(l => l.CompanyBankAccountId == account);
        }

        if (request.FacilityType is { Length: > 0 } facility)
        {
            query = query.Where(l => l.FacilityType == facility);
        }

        if (request.Active is { Length: > 0 } flag)
        {
            var active = ((string[])["1", "true", "on", "yes"]).Contains(flag, StringComparer.Ordinal);
            query = query.Where(l => l.IsActive == active);
        }

        var source = query.OrderBy(l => l.FacilityType).ThenBy(l => l.Id);
        var result = await gridQuery.ExecuteAsync(source, CreditLineGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<CreditLineDto>(values);
        }

        var page = result.Page!;
        var items = mapper.Map<List<CreditLineDto>>(page.Items);
        return GridResult.FromPage(new GridPagedResult<CreditLineDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
