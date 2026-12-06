// <copyright file="ListInvoicePaymentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Handles <see cref="ListInvoicePaymentsQuery"/> (Laravel "InvoicePaymentController::index").
/// </summary>
/// <param name="invoices">The invoice repository.</param>
/// <param name="payments">The payment repository.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListInvoicePaymentsQueryHandler(IRepository<Invoice> invoices, IRepository<InvoicePayment> payments, IMapper mapper)
    : IRequestHandler<ListInvoicePaymentsQuery, IReadOnlyList<InvoicePaymentDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<InvoicePaymentDto>> Handle(ListInvoicePaymentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.InvoiceId, cancellationToken);
    }

    private async Task<IReadOnlyList<InvoicePaymentDto>> HandleCoreAsync(Guid invoiceId, CancellationToken cancellationToken)
    {
        if (!await invoices.AnyAsync(i => i.Id == invoiceId, cancellationToken).ConfigureAwait(false))
        {
            throw EntityNotFoundException.For(nameof(Invoice), invoiceId);
        }

        var rows = await payments.ListAsync(p => p.InvoiceId == invoiceId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(p => p.PaidAt).ThenBy(p => p.CreatedAt).ThenBy(p => p.Id).Select(mapper.Map<InvoicePaymentDto>)];
    }
}
