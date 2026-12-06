// <copyright file="GetInvoiceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Handles <see cref="GetInvoiceQuery"/>.
/// </summary>
/// <param name="invoices">The invoice repository.</param>
/// <param name="assembler">The DTO assembler.</param>
public sealed class GetInvoiceQueryHandler(IRepository<Invoice> invoices, InvoiceAssembler assembler) : IRequestHandler<GetInvoiceQuery, InvoiceDto>
{
    /// <inheritdoc/>
    public Task<InvoiceDto> Handle(GetInvoiceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<InvoiceDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var invoice = await invoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Invoice), id);
        return await assembler.AssembleAsync(invoice, cancellationToken).ConfigureAwait(false);
    }
}
