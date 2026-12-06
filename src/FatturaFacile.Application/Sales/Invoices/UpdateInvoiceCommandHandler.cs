// <copyright file="UpdateInvoiceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Handles <see cref="UpdateInvoiceCommand"/> (Laravel "InvoiceController::update").
/// </summary>
/// <param name="invoices">The invoice repository.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateInvoiceCommandHandler(IRepository<Invoice> invoices, InvoiceAssembler assembler, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateInvoiceCommand, InvoiceDto>
{
    /// <inheritdoc/>
    public Task<InvoiceDto> Handle(UpdateInvoiceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InvoiceDto> HandleCoreAsync(UpdateInvoiceCommand command, CancellationToken cancellationToken)
    {
        var invoice = await invoices.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Invoice), command.Id);
        InvoiceLifecycleRules.AssertUpdatable(invoice);
        if (command.DueDate.HasValue)
        {
            InvoiceLifecycleRules.AssertDueDateChangeable(invoice, command.DueDate.Value);
            invoice.SetDueDate(command.DueDate.Value);
        }

        if (command.Notes.HasValue)
        {
            invoice.SetNotes(command.Notes.Value);
        }

        if (command.Locale.HasValue)
        {
            invoice.SetLocale(command.Locale.Value);
        }

        invoices.Update(invoice);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(invoice, cancellationToken).ConfigureAwait(false);
    }
}
