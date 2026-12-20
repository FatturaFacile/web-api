// <copyright file="ListPortalInvoicesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Handles <see cref="ListPortalInvoicesQuery"/>.
/// </summary>
/// <param name="tokenService">The portal token service.</param>
/// <param name="invoices">The invoice repository.</param>
/// <param name="invoiceItems">The invoice line repository.</param>
/// <param name="gridQuery">The grid query engine.</param>
public sealed class ListPortalInvoicesQueryHandler(
    PortalTokenService tokenService,
    IRepository<Invoice> invoices,
    IRepository<InvoiceItem> invoiceItems,
    IGridQuery gridQuery)
    : IRequestHandler<ListPortalInvoicesQuery, GridResult<PortalInvoiceDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PortalInvoiceDto>> Handle(ListPortalInvoicesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PortalInvoiceDto>> HandleCoreAsync(ListPortalInvoicesQuery request, CancellationToken cancellationToken)
    {
        var session = await tokenService.ResolveTokenAsync(request.BearerToken, PortalAccessToken.SessionTokenType, cancellationToken).ConfigureAwait(false);

        var query = invoices.Query()
            .Where(i => i.ContactId == session.ContactId && i.InvoiceType != InvoiceTypes.Proforma);

        if (!string.IsNullOrWhiteSpace(request.PaymentStatus))
        {
            var status = request.PaymentStatus.Trim();
            query = query.Where(i => i.PaymentStatus == status);
        }

        query = query
            .OrderByDescending(i => i.Date)
            .ThenByDescending(i => i.CreatedAt)
            .ThenBy(i => i.Id);

        var result = await gridQuery.ExecuteAsync(
            query,
            PortalInvoiceListing.Columns,
            request.Grid,
            rows => rows.Select(i => new PortalInvoiceDto(
                i.Id,
                i.InvoiceNumber,
                i.Date,
                i.DueDate,
                i.Currency,
                i.TotalNet,
                i.TotalTax,
                i.TotalGross,
                i.TotalPaid,
                i.PaymentStatus,
                i.PaymentStatus == InvoiceStatuses.Paid,
                i.Notes,
                Items: null)),
            cancellationToken).ConfigureAwait(false);

        if (result.Page is not { } page || page.Items.Count == 0)
        {
            return result;
        }

        var invoiceIds = page.Items.Select(i => i.Id).ToList();
        var items = await invoiceItems.ListAsync(item => invoiceIds.Contains(item.InvoiceId), cancellationToken).ConfigureAwait(false);
        var byInvoice = items
            .GroupBy(item => item.InvoiceId)
            .ToDictionary(
                g => g.Key,
                IReadOnlyList<PortalInvoiceItemDto> (g) => g.OrderBy(x => x.Position)
                    .Select(x => new PortalInvoiceItemDto(
                        x.Id,
                        x.Description,
                        x.Quantity,
                        x.UnitPrice,
                        x.TaxRate,
                        x.LineTotal))
                    .ToList());

        return result.Map(dto => dto with
        {
            Items = byInvoice.GetValueOrDefault(dto.Id, []),
        });
    }
}
