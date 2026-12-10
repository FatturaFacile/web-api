// <copyright file="TestCarrierConnectionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Carriers;

/// <summary>
/// Handles <see cref="TestCarrierConnectionCommand"/>.
/// </summary>
/// <param name="carriers">The carriers.</param>
/// <param name="preparer">The check of the connection settings.</param>
/// <param name="gateway">The carrier APIs.</param>
public sealed class TestCarrierConnectionCommandHandler(IRepository<ShippingCarrier> carriers, CarrierCallPreparer preparer, ICarrierGateway gateway)
    : IRequestHandler<TestCarrierConnectionCommand, CarrierConnectionDto>
{
    /// <inheritdoc/>
    public Task<CarrierConnectionDto> Handle(TestCarrierConnectionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CarrierConnectionDto> HandleCoreAsync(TestCarrierConnectionCommand request, CancellationToken cancellationToken)
    {
        var carrier = await carriers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(ShippingCarrier), request.Id);
        var prepared = preparer.Prepare(carrier);
        if (!string.Equals(prepared.Definition.Driver, CarrierDrivers.Local, StringComparison.Ordinal))
        {
            await gateway.TestConnectionAsync(carrier, prepared.Credentials, cancellationToken).ConfigureAwait(false);
        }

        return new CarrierConnectionDto(Ok: true, carrier.Driver);
    }
}
