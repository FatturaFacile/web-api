// <copyright file="DeleteInvoiceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Handles <see cref="DeleteInvoiceCommand"/> (Laravel "InvoiceController::destroy"): the invoice is soft deleted, its
/// lines stay stored like in Laravel.
/// </summary>
/// <param name="invoices">The invoice repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteInvoiceCommandHandler(IRepository<Invoice> invoices, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteInvoiceCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteInvoiceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var invoice = await invoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Invoice), id);
        InvoiceLifecycleRules.AssertDeletable(invoice);
        invoices.Remove(invoice);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
