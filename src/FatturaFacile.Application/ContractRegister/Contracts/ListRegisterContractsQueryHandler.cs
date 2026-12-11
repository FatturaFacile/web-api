// <copyright file="ListRegisterContractsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractRegister.Contracts;

/// <summary>
/// Handles <see cref="ListRegisterContractsQuery"/>: the customer part of the legacy union is empty until service management is ported.
/// </summary>
/// <param name="contracts">The supplier contracts.</param>
/// <param name="calendar">The calendar of the active company.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListRegisterContractsQueryHandler(IRepository<SupplierContract> contracts, ITenantCalendar calendar, IGridQuery gridQuery)
    : IRequestHandler<ListRegisterContractsQuery, GridResult<RegisterContractDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RegisterContractDto>> Handle(ListRegisterContractsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    private static IQueryable<SupplierContract> Narrow(IQueryable<SupplierContract> query, ListRegisterContractsQuery request, DateOnly today)
    {
        if (string.Equals(request.Kind, ContractKinds.Customer, StringComparison.Ordinal))
        {
            return query.Where(_ => false);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(c => c.Status == status);
        }

        if (!string.IsNullOrEmpty(request.Search))
        {
            var term = request.Search.ToLowerInvariant();
            query = query.Where(c => c.ContractNumber.ToLower().Contains(term) || c.Title.ToLower().Contains(term));
        }

        if (request.ExpiringWithinDays is > 0 and var days)
        {
            var last = today.AddDays(days);
            query = query.Where(c => c.EndsAt >= today && c.EndsAt <= last);
        }

        return query;
    }

    private async Task<GridResult<RegisterContractDto>> HandleCoreAsync(ListRegisterContractsQuery request, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var source = Narrow(contracts.Query(), request, today).OrderBy(c => c.EndsAt).ThenBy(c => c.Id);
        var result = await gridQuery.ExecuteAsync(source, RegisterContractGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<RegisterContractDto>(values);
        }

        var page = result.Page!;
        var items = page.Items.Select(c => ContractRegisterPresenter.PresentContract(c, today)).ToArray();
        return GridResult.FromPage(new GridPagedResult<RegisterContractDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
