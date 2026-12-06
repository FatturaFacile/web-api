// <copyright file="ReceivePassiveInvoiceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Purchases.SupplierInvoices;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Purchases.PassiveInvoices;

/// <summary>
/// Handles <see cref="ReceivePassiveInvoiceCommand"/> (Laravel "SupplierInvoiceController::receiveXml").
/// </summary>
/// <param name="receiver">The service that registers the documents of the file.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReceivePassiveInvoiceCommandHandler(PassiveInvoiceReceiver receiver, PassiveInvoiceAssembler assembler, IUnitOfWork unitOfWork)
    : IRequestHandler<ReceivePassiveInvoiceCommand, IReadOnlyList<ReceivedPassiveInvoiceDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ReceivedPassiveInvoiceDto>> Handle(ReceivePassiveInvoiceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ReceivedPassiveInvoiceDto>> HandleCoreAsync(ReceivePassiveInvoiceCommand request, CancellationToken cancellationToken)
    {
        var results = await receiver.ReceiveAsync(request.Content!, request.FileName, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var dtos = new List<ReceivedPassiveInvoiceDto>();
        foreach (var result in results)
        {
            var invoice = await assembler.AssembleAsync(result.Invoice, cancellationToken).ConfigureAwait(false);
            dtos.Add(new ReceivedPassiveInvoiceDto(result.Duplicate, invoice));
        }

        return dtos;
    }
}
