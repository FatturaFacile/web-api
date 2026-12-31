// <copyright file="ListPaymentLinksQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Portal;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Integrations.Payments;

/// <summary>Handles <see cref="ListPaymentLinksQuery"/>.</summary>
/// <param name="links">The links.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPaymentLinksQueryHandler(IRepository<PortalPaymentLink> links, IGridQuery grid, IMapper mapper)
    : IRequestHandler<ListPaymentLinksQuery, GridResult<PaymentLinkDto>>
{
    private static readonly GridColumnMap<PortalPaymentLink> Columns = new GridColumnMap<PortalPaymentLink>()
        .Add("id", l => l.Id)
        .Add("provider", l => l.Provider)
        .Add("status", l => l.Status)
        .Add("amount", l => l.Amount)
        .Add("currency", l => l.Currency)
        .Add("created_at", l => l.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<PaymentLinkDto>> Handle(ListPaymentLinksQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PaymentLinkDto>> HandleCoreAsync(ListPaymentLinksQuery request, CancellationToken cancellationToken)
    {
        var filtered = links.Query();
        if (request.InvoiceId is { } invoiceId)
        {
            filtered = filtered.Where(l => l.InvoiceId == invoiceId);
        }

        var source = filtered.OrderByDescending(l => l.CreatedAt).ThenByDescending(l => l.Id);
        var result = await grid.ExecuteAsync(source, Columns, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<PaymentLinkDto>(result.Values!);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<PaymentLinkDto>([.. page.Items.Select(mapper.Map<PaymentLinkDto>)], page.Total, page.CurrentPage, page.PerPage));
    }
}
