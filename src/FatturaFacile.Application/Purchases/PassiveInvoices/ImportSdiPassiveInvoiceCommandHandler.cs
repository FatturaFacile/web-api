// <copyright file="ImportSdiPassiveInvoiceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Purchases.PassiveInvoices;

/// <summary>
/// Handles <see cref="ImportSdiPassiveInvoiceCommand"/> (Laravel "PurchasesController::importSdi").
/// </summary>
/// <param name="receiver">The service that registers the documents of the file.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ImportSdiPassiveInvoiceCommandHandler(PassiveInvoiceReceiver receiver, IRepository<Contact> contacts, IUnitOfWork unitOfWork)
    : IRequestHandler<ImportSdiPassiveInvoiceCommand, ImportSdiResult>
{
    /// <inheritdoc/>
    public Task<ImportSdiResult> Handle(ImportSdiPassiveInvoiceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ImportSdiResult> HandleCoreAsync(ImportSdiPassiveInvoiceCommand request, CancellationToken cancellationToken)
    {
        var results = await receiver.ReceiveAsync(request.Content!, request.FileName, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var first = results[0].Invoice;
        var created = results.Any(result => !result.Duplicate);
        var supplier = await contacts.GetByIdAsync(first.SupplierId, cancellationToken).ConfigureAwait(false);
        var summary = new ImportedSdiInvoiceDto(first.Id, first.InvoiceNumber, first.Date, first.TotalAmount, supplier?.CompanyName, !created, results.Count);
        return new ImportSdiResult(summary, created);
    }
}
