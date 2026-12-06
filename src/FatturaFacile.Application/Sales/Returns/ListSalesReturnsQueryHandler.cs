// <copyright file="ListSalesReturnsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using AutoMapper.QueryableExtensions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Returns;

/// <summary>
/// Handles <see cref="ListSalesReturnsQuery"/>: the returns with the summary of their customer, without their lines.
/// </summary>
/// <param name="returns">The return repository.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListSalesReturnsQueryHandler(
    IRepository<SalesReturn> returns,
    IRepository<Contact> contacts,
    IGridQuery gridQuery,
    IMapper mapper)
    : IRequestHandler<ListSalesReturnsQuery, GridResult<SalesReturnDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<SalesReturnDto>> Handle(ListSalesReturnsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<SalesReturnDto>> HandleCoreAsync(ListSalesReturnsQuery request, CancellationToken cancellationToken)
    {
        var query = returns.Query();
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var status = request.Status.Trim();
            query = query.Where(r => r.Status == status);
        }

        if (request.ContactId is { } contactId)
        {
            query = query.Where(r => r.ContactId == contactId);
        }

        var result = await gridQuery.ExecuteAsync(
            query.OrderByDescending(r => r.Date).ThenByDescending(r => r.ReturnNumber).ThenBy(r => r.Id),
            SalesReturnListing.Columns,
            request.Grid,
            rows => rows.ProjectTo<SalesReturnDto>(mapper.ConfigurationProvider),
            cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return result;
        }

        var contactIds = page.Items.Select(r => r.ContactId).Distinct().ToList();
        var names = (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.Id, c => new SalesReturnContactDto(c.Id, c.DisplayName));
        return result.Map(salesReturn => salesReturn with { Contact = names.GetValueOrDefault(salesReturn.ContactId) });
    }
}
