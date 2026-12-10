// <copyright file="ListRecurringContractsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.RecurringContracts.Contracts;

/// <summary>
/// Handles <see cref="ListRecurringContractsQuery"/>: the legacy filters narrow the list, the grid engine pages, sorts and
/// filters it, and the newest contracts come first.
/// </summary>
/// <param name="contracts">The contracts.</param>
/// <param name="contacts">The contacts, for the customer name search.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="presenter">The contract presenter.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
public sealed class ListRecurringContractsQueryHandler(
    IRepository<RecurringContract> contracts,
    IRepository<Contact> contacts,
    IGridQuery gridQuery,
    RecurringContractPresenter presenter,
    ITenantCalendar calendar) : IRequestHandler<ListRecurringContractsQuery, GridResult<RecurringContractDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RecurringContractDto>> Handle(ListRecurringContractsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<RecurringContractDto>> HandleCoreAsync(ListRecurringContractsQuery request, CancellationToken cancellationToken)
    {
        var source = await FilterAsync(contracts.Query(), request.Filter, cancellationToken).ConfigureAwait(false);
        var result = await gridQuery.ExecuteAsync(source.OrderByDescending(c => c.CreatedAt), RecurringContractGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<RecurringContractDto>(values);
        }

        var page = result.Page!;
        var views = await presenter.PresentManyAsync([.. page.Items], includeLogs: false, cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<RecurringContractDto>([.. views], page.Total, page.CurrentPage, page.PerPage));
    }

    private async Task<IQueryable<RecurringContract>> FilterAsync(IQueryable<RecurringContract> query, RecurringContractFilter filter, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(filter.Status))
        {
            var status = filter.Status;
            query = query.Where(c => c.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(filter.ContractType))
        {
            var type = filter.ContractType;
            query = query.Where(c => c.ContractType == type);
        }

        if (Guid.TryParse(filter.CustomerId, out var customer))
        {
            query = query.Where(c => c.CustomerId == customer);
        }

        if (DateOnly.TryParseExact(filter.DueBefore, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dueBefore))
        {
            query = query.Where(c => c.NextBillingDate <= dueBefore);
        }

        if (int.TryParse(filter.RenewingWithinDays, NumberStyles.Integer, CultureInfo.InvariantCulture, out var days))
        {
            var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
            var limit = today.AddDays(days);
            query = query.Where(c => c.EndDate != null && c.EndDate >= today && c.EndDate <= limit);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var text = filter.Search.Trim().ToLowerInvariant();
            var customerIds = contacts.Query().Where(c => c.CompanyName != null && c.CompanyName.ToLowerInvariant().Contains(text)).Select(c => c.Id);
            query = query.Where(c => c.ContractNumber.ToLowerInvariant().Contains(text) || c.Title.ToLowerInvariant().Contains(text) || customerIds.Contains(c.CustomerId));
        }

        return query;
    }
}
