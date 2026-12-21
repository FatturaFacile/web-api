// <copyright file="ListMagicLinkInvoicesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Handles <see cref="ListMagicLinkInvoicesQuery"/>.
/// </summary>
/// <param name="tokenService">The portal token service.</param>
/// <param name="invoices">The invoice repository.</param>
/// <param name="invoiceItems">The invoice item repository.</param>
/// <param name="gridQuery">The grid query engine.</param>
public sealed class ListMagicLinkInvoicesQueryHandler(
    PortalTokenService tokenService,
    IRepository<Invoice> invoices,
    IRepository<InvoiceItem> invoiceItems,
    IGridQuery gridQuery)
    : IRequestHandler<ListMagicLinkInvoicesQuery, GridResult<PortalInvoiceDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PortalInvoiceDto>> Handle(ListMagicLinkInvoicesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PortalInvoiceDto>> HandleCoreAsync(ListMagicLinkInvoicesQuery request, CancellationToken cancellationToken)
    {
        var accessToken = await tokenService.ResolveTokenAsync(request.Token, requiredType: null, cancellationToken).ConfigureAwait(false);
        var scopedId = PortalScopeGuard.GetScopedRecordId(accessToken, "App\\Models\\Invoice", nameof(Invoice), "invoice");

        var query = invoices.Query()
            .Where(i => i.ContactId == accessToken.ContactId);

        if (scopedId is { } id)
        {
            query = query.Where(i => i.Id == id);
        }

        query = query
            .OrderByDescending(i => i.Date)
            .ThenByDescending(i => i.CreatedAt)
            .ThenBy(i => i.Id);

        return await PortalInvoiceMapper.ExecuteGridAsync(query, request.Grid, gridQuery, invoiceItems, cancellationToken).ConfigureAwait(false);
    }
}
