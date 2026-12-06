// <copyright file="ListSupplierInvoicesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using AutoMapper.QueryableExtensions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Purchases.SupplierInvoices;

/// <summary>
/// Handles <see cref="ListSupplierInvoicesQuery"/>: every row carries the name of its supplier.
/// </summary>
/// <param name="invoices">The document repository.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListSupplierInvoicesQueryHandler(
    IRepository<PassiveInvoice> invoices,
    IRepository<Contact> contacts,
    IGridQuery gridQuery,
    IMapper mapper)
    : IRequestHandler<ListSupplierInvoicesQuery, GridResult<PassiveInvoiceDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PassiveInvoiceDto>> Handle(ListSupplierInvoicesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PassiveInvoiceDto>> HandleCoreAsync(ListSupplierInvoicesQuery request, CancellationToken cancellationToken)
    {
        var query = invoices.Query();
        if (request.SupplierId is { } supplierId)
        {
            query = query.Where(i => i.SupplierId == supplierId);
        }

        if (!string.IsNullOrWhiteSpace(request.DocumentType))
        {
            var documentType = request.DocumentType.Trim();
            query = query.Where(i => i.DocumentType == documentType);
        }

        if (!string.IsNullOrWhiteSpace(request.PaymentStatus))
        {
            var paymentStatus = request.PaymentStatus.Trim();
            query = query.Where(i => i.PaymentStatus == paymentStatus);
        }

        var result = await gridQuery.ExecuteAsync(
            query.OrderByDescending(i => i.Date).ThenByDescending(i => i.CreatedAt).ThenBy(i => i.Id),
            PassiveInvoiceListing.Columns,
            request.Grid,
            rows => rows.ProjectTo<PassiveInvoiceDto>(mapper.ConfigurationProvider),
            cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return result;
        }

        var supplierIds = page.Items.Select(i => i.SupplierId).Distinct().ToList();
        var names = (await contacts.ListAsync(c => supplierIds.Contains(c.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.Id, PassiveInvoiceAssembler.NameOf);
        return result.Map(invoice => invoice with { SupplierName = names.GetValueOrDefault(invoice.SupplierId) });
    }
}
