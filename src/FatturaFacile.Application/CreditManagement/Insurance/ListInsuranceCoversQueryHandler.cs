// <copyright file="ListInsuranceCoversQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Insurance;

/// <summary>Handles <see cref="ListInsuranceCoversQuery"/>.</summary>
/// <param name="covers">The covers.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="presenter">The answer builder.</param>
public sealed class ListInsuranceCoversQueryHandler(IRepository<CreditInsuranceCover> covers, IGridQuery gridQuery, InsurancePresenter presenter)
    : IRequestHandler<ListInsuranceCoversQuery, GridResult<InsuranceCoverDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<InsuranceCoverDto>> Handle(ListInsuranceCoversQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<InsuranceCoverDto>> HandleCoreAsync(ListInsuranceCoversQuery request, CancellationToken cancellationToken)
    {
        var query = covers.Query();
        if (Guid.TryParse(request.PolicyId, out var policy))
        {
            query = query.Where(c => c.PolicyId == policy);
        }

        if (Guid.TryParse(request.CustomerId, out var customer))
        {
            query = query.Where(c => c.CustomerId == customer);
        }

        if (request.Status is { Length: > 0 } status)
        {
            query = query.Where(c => c.Status == status);
        }

        var ordered = query.OrderByDescending(c => c.CreatedAt).ThenByDescending(c => c.Id);
        var result = await gridQuery.ExecuteAsync(ordered, InsuranceCoverGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<InsuranceCoverDto>(values);
        }

        var page = result.Page!;
        var items = await presenter.CoversAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<InsuranceCoverDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
