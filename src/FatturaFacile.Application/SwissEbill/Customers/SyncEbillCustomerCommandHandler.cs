// <copyright file="SyncEbillCustomerCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Application.SwissEbill.Gateways;
using MediatR;

namespace FatturaFacile.Application.SwissEbill.Customers;

/// <summary>
/// Handles <see cref="SyncEbillCustomerCommand"/>.
/// </summary>
/// <param name="customers">The customer directory.</param>
public sealed class SyncEbillCustomerCommandHandler(EbillCustomerDirectory customers)
    : IRequestHandler<SyncEbillCustomerCommand, EbillCustomerSyncDto>
{
    /// <inheritdoc />
    public Task<EbillCustomerSyncDto> Handle(SyncEbillCustomerCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EbillCustomerSyncDto> HandleCoreAsync(SyncEbillCustomerCommand request, CancellationToken cancellationToken)
    {
        var contact = await customers.RequireAsync(request.CustomerId, cancellationToken).ConfigureAwait(false);
        try
        {
            var record = await customers.SyncAsync(contact, request.ForceRefresh, cancellationToken).ConfigureAwait(false);
            return new EbillCustomerSyncDto(EbillCustomerDto.From(contact), record);
        }
        catch (EbillGatewayException exception)
        {
            throw EbillGatewayFailures.ToUpstream(exception);
        }
    }
}
