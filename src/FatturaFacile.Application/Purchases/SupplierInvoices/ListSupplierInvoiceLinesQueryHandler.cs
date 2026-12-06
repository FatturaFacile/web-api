// <copyright file="ListSupplierInvoiceLinesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Purchases.SupplierInvoices;

/// <summary>
/// Handles <see cref="ListSupplierInvoiceLinesQuery"/>.
/// </summary>
/// <param name="invoices">The document repository.</param>
/// <param name="lines">The line repository.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListSupplierInvoiceLinesQueryHandler(IRepository<PassiveInvoice> invoices, IRepository<PassiveInvoiceLine> lines, IMapper mapper)
    : IRequestHandler<ListSupplierInvoiceLinesQuery, IReadOnlyList<PassiveInvoiceLineDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PassiveInvoiceLineDto>> Handle(ListSupplierInvoiceLinesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<IReadOnlyList<PassiveInvoiceLineDto>> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        if (!await invoices.AnyAsync(i => i.Id == id, cancellationToken).ConfigureAwait(false))
        {
            throw EntityNotFoundException.For(nameof(PassiveInvoice), id);
        }

        var rows = await lines.ListAsync(l => l.PassiveInvoiceId == id, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(l => l.LineNumber).ThenBy(l => l.Id).Select(mapper.Map<PassiveInvoiceLineDto>)];
    }
}
