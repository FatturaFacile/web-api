// <copyright file="ListSelfInvoicesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Esterometro;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Esterometro;

/// <summary>Handles <see cref="ListSelfInvoicesQuery"/>.</summary>
/// <param name="invoices">The self-invoices.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListSelfInvoicesQueryHandler(IRepository<SelfInvoice> invoices, IGridQuery gridQuery, SelfInvoicePresenter presenter)
    : IRequestHandler<ListSelfInvoicesQuery, GridResult<SelfInvoiceDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<SelfInvoiceDto>> Handle(ListSelfInvoicesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<SelfInvoiceDto>> HandleCoreAsync(ListSelfInvoicesQuery request, CancellationToken cancellationToken)
    {
        var source = invoices.Query();
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim().ToLowerInvariant();
            source = source.Where(i => i.DocumentNumber.ToLowerInvariant().Contains(term)
                || i.SupplierName.ToLowerInvariant().Contains(term)
                || (i.OriginalInvoiceNumber != null && i.OriginalInvoiceNumber.ToLowerInvariant().Contains(term)));
        }

        var ordered = source.OrderByDescending(i => i.IntegrationDate).ThenByDescending(i => i.SequentialNumber).ThenBy(i => i.Id);
        var result = await gridQuery.ExecuteAsync(ordered, EsterometroListings.SelfInvoices, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var presented = result.Page is { } page
            ? await presenter.PresentPageAsync([.. page.Items], request.IncludeXml, cancellationToken).ConfigureAwait(false)
            : new Dictionary<Guid, SelfInvoiceDto>();
        return result.Map(p => presented[p.Id]);
    }
}
