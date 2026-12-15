// <copyright file="ListRemittancesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>Handles <see cref="ListRemittancesQuery"/>.</summary>
/// <param name="batches">The remittances.</param>
/// <param name="gridQuery">The grid.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListRemittancesQueryHandler(IRepository<CollectionRemittanceBatch> batches, IGridQuery gridQuery, RemittancePresenter presenter)
    : IRequestHandler<ListRemittancesQuery, GridResult<RemittanceBatchDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RemittanceBatchDto>> Handle(ListRemittancesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static DateOnly? Day(string? value) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;

    private static IQueryable<CollectionRemittanceBatch> Filter(IQueryable<CollectionRemittanceBatch> query, ListRemittancesQuery request)
    {
        if (request.BatchType is { Length: > 0 } type)
        {
            query = query.Where(b => b.BatchType == type);
        }

        if (request.AccountingMode is { Length: > 0 } mode)
        {
            query = query.Where(b => b.AccountingMode == mode);
        }

        if (request.Status is { Length: > 0 } status)
        {
            query = query.Where(b => b.Status == status);
        }

        if (request.BankAccountId is { Length: > 0 })
        {
            var account = Guid.TryParse(request.BankAccountId, out var parsed) ? parsed : Guid.Empty;
            query = query.Where(b => b.CompanyBankAccountId == account);
        }

        if (Day(request.From) is { } from)
        {
            query = query.Where(b => b.RemittanceDate >= from);
        }

        if (Day(request.To) is { } to)
        {
            query = query.Where(b => b.RemittanceDate <= to);
        }

        return query;
    }

    private async Task<GridResult<RemittanceBatchDto>> HandleCoreAsync(ListRemittancesQuery request, CancellationToken cancellationToken)
    {
        var source = Filter(batches.Query(), request).OrderByDescending(b => b.BatchNumber);
        var result = await gridQuery.ExecuteAsync(source, RemittanceGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<RemittanceBatchDto>(values);
        }

        var page = result.Page!;
        var rows = await presenter.ListAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<RemittanceBatchDto>(rows, page.Total, page.CurrentPage, page.PerPage));
    }
}
