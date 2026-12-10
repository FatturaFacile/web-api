// <copyright file="QuoteCarrierRatesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Carriers;

/// <summary>
/// Handles <see cref="QuoteCarrierRatesCommand"/> (the legacy "ShippingManager::rates()").
/// </summary>
/// <param name="carriers">The carriers.</param>
/// <param name="preparer">The check of the connection settings.</param>
/// <param name="gateway">The carrier APIs.</param>
public sealed class QuoteCarrierRatesCommandHandler(IRepository<ShippingCarrier> carriers, CarrierCallPreparer preparer, ICarrierGateway gateway)
    : IRequestHandler<QuoteCarrierRatesCommand, IReadOnlyList<CarrierRateDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CarrierRateDto>> Handle(QuoteCarrierRatesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CarrierRateDto>> HandleCoreAsync(QuoteCarrierRatesCommand request, CancellationToken cancellationToken)
    {
        var carrier = await carriers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(ShippingCarrier), request.Id);
        if (!carrier.IsActive)
        {
            throw InventoryErrors.InactiveCarrier(carrier.Code);
        }

        var definition = CarrierDrivers.Find(carrier.Driver) ?? throw InventoryErrors.DriverUnavailable(carrier.Driver);
        if (!definition.Capabilities.Rates)
        {
            throw InventoryErrors.NoRates(carrier.Code);
        }

        var prepared = preparer.Prepare(carrier);
        var parcel = new CarrierRateRequest(request.PackagesCount.Value ?? 1, request.GrossWeightKg.Value, request.Recipient.Value!);
        return await gateway.QuoteAsync(carrier, prepared.Credentials, parcel, cancellationToken).ConfigureAwait(false);
    }
}
