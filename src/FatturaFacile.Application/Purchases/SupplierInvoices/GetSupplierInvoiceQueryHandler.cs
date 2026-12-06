// <copyright file="GetSupplierInvoiceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Purchases.SupplierInvoices;

/// <summary>
/// Handles <see cref="GetSupplierInvoiceQuery"/>.
/// </summary>
/// <param name="invoices">The document repository.</param>
/// <param name="assembler">The DTO assembler.</param>
public sealed class GetSupplierInvoiceQueryHandler(IRepository<PassiveInvoice> invoices, PassiveInvoiceAssembler assembler)
    : IRequestHandler<GetSupplierInvoiceQuery, PassiveInvoiceDto>
{
    /// <inheritdoc/>
    public Task<PassiveInvoiceDto> Handle(GetSupplierInvoiceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<PassiveInvoiceDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var invoice = await invoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PassiveInvoice), id);
        return await assembler.AssembleAsync(invoice, cancellationToken).ConfigureAwait(false);
    }
}
