// <copyright file="CreditSupplierReturnCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Returns.CustomerReturns;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.SupplierReturns;

/// <summary>
/// Handles <see cref="CreditSupplierReturnCommand"/> (Laravel "SupplierReturnService::credit"): the credit of the supplier is
/// recorded on a shipped return.
/// </summary>
/// <param name="reader">The return reader.</param>
/// <param name="returns">The supplier returns.</param>
/// <param name="clock">The clock.</param>
/// <param name="events">The document events.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreditSupplierReturnCommandHandler(
    SupplierReturnReader reader,
    IRepository<SupplierReturn> returns,
    IDateTimeProvider clock,
    IDocumentEventRecorder events,
    IUnitOfWork unitOfWork) : IRequestHandler<CreditSupplierReturnCommand, SupplierReturnDto>
{
    /// <inheritdoc/>
    public Task<SupplierReturnDto> Handle(CreditSupplierReturnCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SupplierReturnDto> HandleCoreAsync(CreditSupplierReturnCommand command, CancellationToken cancellationToken)
    {
        var supplierReturn = await reader.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (!SupplierReturnStatuses.CanMove(supplierReturn.Status, SupplierReturnStatuses.Credited))
        {
            throw ReturnsErrors.Transition(supplierReturn.Status, SupplierReturnStatuses.Credited);
        }

        var received = ReturnEligibilityCalculator.Cents(command.CreditReceived.Value!.Value);
        supplierReturn.Credit(clock.UtcNow, received);
        returns.Update(supplierReturn);
        await events.RecordAsync(SupplierReturnWriter.EventType, supplierReturn.Id, "supplier_return_credited", new Dictionary<string, object?>(StringComparer.Ordinal) { ["credit_received"] = received }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(supplierReturn, cancellationToken).ConfigureAwait(false);
    }
}
