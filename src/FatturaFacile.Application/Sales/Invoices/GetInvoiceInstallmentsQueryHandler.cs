// <copyright file="GetInvoiceInstallmentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Handles <see cref="GetInvoiceInstallmentsQuery"/>.
/// </summary>
/// <param name="invoices">The invoice repository.</param>
/// <param name="scheduler">The payment schedule.</param>
public sealed class GetInvoiceInstallmentsQueryHandler(IRepository<Invoice> invoices, InvoiceInstallmentScheduler scheduler)
    : IRequestHandler<GetInvoiceInstallmentsQuery, InvoiceInstallmentsDto>
{
    /// <inheritdoc />
    public Task<InvoiceInstallmentsDto> Handle(GetInvoiceInstallmentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<InvoiceInstallmentsDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var invoice = await invoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Invoice), id);
        return await scheduler.ScheduleOfAsync(invoice, cancellationToken).ConfigureAwait(false);
    }
}
