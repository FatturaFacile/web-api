// <copyright file="ListCrmAccountsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Accounts;

/// <summary>Handles <see cref="ListCrmAccountsQuery"/>.</summary>
/// <param name="accounts">The accounts.</param>
/// <param name="grid">The grid.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListCrmAccountsQueryHandler(
    IRepository<CrmAccount> accounts,
    IGridQuery grid,
    CrmAccountPresenter presenter)
    : IRequestHandler<ListCrmAccountsQuery, GridResult<CrmAccountDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CrmAccountDto>> Handle(ListCrmAccountsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CrmAccountDto>> HandleCoreAsync(ListCrmAccountsQuery request, CancellationToken cancellationToken)
    {
        var query = accounts.Query();
        if (!string.IsNullOrEmpty(request.Tier))
        {
            query = query.Where(a => a.Tier == request.Tier);
        }

        if (!string.IsNullOrEmpty(request.ChurnRisk))
        {
            query = query.Where(a => a.ChurnRisk == request.ChurnRisk);
        }

        if (request.ContactId is { } contactId)
        {
            query = query.Where(a => a.ContactId == contactId);
        }

        var search = request.Search?.Trim().ToLowerInvariant();
        if (!string.IsNullOrEmpty(search))
        {
#pragma warning disable CA1304, CA1311, CA1862, MA0011, RCS1155 // The comparison is translated to SQL.
            query = query.Where(a => a.Name.ToLower().Contains(search) || a.AccountNumber.ToLower().Contains(search));
#pragma warning restore CA1304, CA1311, CA1862, MA0011, RCS1155
        }

        var columns = new GridColumnMap<CrmAccount>()
            .Add("name", a => a.Name)
            .Add("tier", a => a.Tier)
            .Add("status", a => a.Status)
            .Add("industry", a => a.Industry)
            .Add("churn_risk", a => a.ChurnRisk)
            .Add("created_at", a => a.CreatedAt);
        var page = await grid.ExecuteAsync(query.OrderBy(a => a.Name).ThenBy(a => a.Id), columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        var items = await presenter.PresentAsync(page.Page is { } rows ? [.. rows.Items] : [], cancellationToken).ConfigureAwait(false);
        var byId = items.ToDictionary(a => a.Id);
        return page.Map(a => byId[a.Id]);
    }
}
