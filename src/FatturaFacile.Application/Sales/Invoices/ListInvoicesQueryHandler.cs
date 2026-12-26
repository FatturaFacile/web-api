// <copyright file="ListInvoicesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using AutoMapper.QueryableExtensions;
using FatturaFacile.Application.CustomFields;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.CustomFields;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Handles <see cref="ListInvoicesQuery"/> (Laravel "InvoiceController::index"): the rows carry the customer summary and
/// the lines.
/// </summary>
/// <param name="invoices">The invoice repository.</param>
/// <param name="items">The line repository.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="customFields">The custom field filters.</param>
public sealed class ListInvoicesQueryHandler(
    IRepository<Invoice> invoices,
    IRepository<InvoiceItem> items,
    IRepository<Contact> contacts,
    IGridQuery gridQuery,
    IMapper mapper,
    CustomFieldListSearch customFields)
    : IRequestHandler<ListInvoicesQuery, GridResult<InvoiceDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<InvoiceDto>> Handle(ListInvoicesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<InvoiceDto>> HandleCoreAsync(ListInvoicesQuery request, CancellationToken cancellationToken)
    {
        var query = invoices.Query();
        if (!string.IsNullOrWhiteSpace(request.PaymentStatus))
        {
            var paymentStatus = request.PaymentStatus.Trim();
            query = query.Where(i => i.PaymentStatus == paymentStatus);
        }

        if (!string.IsNullOrWhiteSpace(request.Jurisdiction))
        {
            var jurisdiction = request.Jurisdiction.Trim().ToUpperInvariant();
            query = query.Where(i => i.Jurisdiction == jurisdiction);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            query = await FilterBySearchAsync(query, request.Search.Trim(), cancellationToken).ConfigureAwait(false);
        }

        var ordered = await customFields.ApplyAsync(CustomFieldEntities.Invoice, query.OrderByDescending(i => i.Date).ThenByDescending(i => i.CreatedAt).ThenBy(i => i.Id), request.CustomFields, cancellationToken).ConfigureAwait(false);
        var result = await gridQuery.ExecuteAsync(
            ordered,
            InvoiceListing.Columns,
            request.Grid,
            rows => rows.ProjectTo<InvoiceDto>(mapper.ConfigurationProvider),
            cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return result;
        }

        var invoiceIds = page.Items.Select(i => i.Id).ToList();
        var contactIds = page.Items.Select(i => i.ContactId).Distinct().ToList();
        var names = (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.Id, InvoiceAssembler.Summarize);
        var lines = (await items.ListAsync(i => invoiceIds.Contains(i.InvoiceId), cancellationToken).ConfigureAwait(false))
            .OrderBy(i => i.Position)
            .ThenBy(i => i.Id)
            .GroupBy(i => i.InvoiceId)
            .ToDictionary(group => group.Key, group => (IReadOnlyList<InvoiceItemDto>)[.. group.Select(mapper.Map<InvoiceItemDto>)]);
        return result.Map(invoice => invoice with
        {
            Contact = names.GetValueOrDefault(invoice.ContactId),
            Items = lines.GetValueOrDefault(invoice.Id) ?? [],
        });
    }

    private async Task<IQueryable<Invoice>> FilterBySearchAsync(IQueryable<Invoice> query, string search, CancellationToken cancellationToken)
    {
        var byCompany = await contacts.ListAsync(c => c.CompanyName != null && c.CompanyName.Contains(search), cancellationToken).ConfigureAwait(false);
        var byFirstName = await contacts.ListAsync(c => c.FirstName != null && c.FirstName.Contains(search), cancellationToken).ConfigureAwait(false);
        var byLastName = await contacts.ListAsync(c => c.LastName != null && c.LastName.Contains(search), cancellationToken).ConfigureAwait(false);
        var matching = byCompany.Concat(byFirstName).Concat(byLastName).Select(c => c.Id).Distinct().ToList();
        return query.Where(i => i.InvoiceNumber.Contains(search) || matching.Contains(i.ContactId));
    }
}
