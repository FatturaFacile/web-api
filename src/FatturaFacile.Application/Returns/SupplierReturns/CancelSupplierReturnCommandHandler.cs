// <copyright file="CancelSupplierReturnCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.SupplierReturns;

/// <summary>
/// Handles <see cref="CancelSupplierReturnCommand"/> (Laravel "SupplierReturnService::cancel"): only a draft is cancelled, and its
/// goods never left the warehouse.
/// </summary>
/// <param name="reader">The return reader.</param>
/// <param name="returns">The supplier returns.</param>
/// <param name="clock">The clock.</param>
/// <param name="events">The document events.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelSupplierReturnCommandHandler(
    SupplierReturnReader reader,
    IRepository<SupplierReturn> returns,
    IDateTimeProvider clock,
    IDocumentEventRecorder events,
    IUnitOfWork unitOfWork) : IRequestHandler<CancelSupplierReturnCommand, SupplierReturnDto>
{
    /// <inheritdoc/>
    public Task<SupplierReturnDto> Handle(CancelSupplierReturnCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SupplierReturnDto> HandleCoreAsync(CancelSupplierReturnCommand command, CancellationToken cancellationToken)
    {
        var supplierReturn = await reader.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (!SupplierReturnStatuses.CanMove(supplierReturn.Status, SupplierReturnStatuses.Cancelled))
        {
            throw ReturnsErrors.Transition(supplierReturn.Status, SupplierReturnStatuses.Cancelled);
        }

        supplierReturn.Cancel(clock.UtcNow);
        returns.Update(supplierReturn);
        await events.RecordAsync(SupplierReturnWriter.EventType, supplierReturn.Id, "supplier_return_cancelled", payload: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(supplierReturn, cancellationToken).ConfigureAwait(false);
    }
}
