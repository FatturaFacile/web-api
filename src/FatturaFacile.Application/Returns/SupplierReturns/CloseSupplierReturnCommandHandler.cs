// <copyright file="CloseSupplierReturnCommandHandler.cs" company="Fattura Facile">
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
/// Handles <see cref="CloseSupplierReturnCommand"/> (Laravel "SupplierReturnService::close"): a shipped or credited return is closed
/// and final.
/// </summary>
/// <param name="reader">The return reader.</param>
/// <param name="returns">The supplier returns.</param>
/// <param name="clock">The clock.</param>
/// <param name="events">The document events.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CloseSupplierReturnCommandHandler(
    SupplierReturnReader reader,
    IRepository<SupplierReturn> returns,
    IDateTimeProvider clock,
    IDocumentEventRecorder events,
    IUnitOfWork unitOfWork) : IRequestHandler<CloseSupplierReturnCommand, SupplierReturnDto>
{
    /// <inheritdoc/>
    public Task<SupplierReturnDto> Handle(CloseSupplierReturnCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SupplierReturnDto> HandleCoreAsync(CloseSupplierReturnCommand command, CancellationToken cancellationToken)
    {
        var supplierReturn = await reader.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (!SupplierReturnStatuses.CanMove(supplierReturn.Status, SupplierReturnStatuses.Closed))
        {
            throw ReturnsErrors.Transition(supplierReturn.Status, SupplierReturnStatuses.Closed);
        }

        supplierReturn.Close(clock.UtcNow);
        returns.Update(supplierReturn);
        await events.RecordAsync(SupplierReturnWriter.EventType, supplierReturn.Id, "supplier_return_closed", payload: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(supplierReturn, cancellationToken).ConfigureAwait(false);
    }
}
