// <copyright file="CarrierServiceLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.CarrierServices;

/// <summary>
/// The checks of the carrier service form that need the database: the unique code and the carrier of the company.
/// </summary>
/// <param name="services">The carrier services.</param>
/// <param name="carriers">The shipping carriers.</param>
public sealed class CarrierServiceLookups(IRepository<CarrierService> services, IRepository<ShippingCarrier> carriers)
{
    /// <summary>Checks the code and the carrier of the form.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The form.</param>
    /// <param name="shippingCarrierId">The carrier of a new service; unused when a service is changed.</param>
    /// <param name="ignoredService">The service being changed, whose own code is allowed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the checks are done.</returns>
    public Task CheckAsync(ICollection<ValidationFailure> failures, ICarrierServiceBody body, Optional<Guid?> shippingCarrierId, Guid? ignoredService, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        return CheckCoreAsync(failures, body, shippingCarrierId, ignoredService, cancellationToken);
    }

    private async Task CheckCoreAsync(ICollection<ValidationFailure> failures, ICarrierServiceBody body, Optional<Guid?> shippingCarrierId, Guid? ignoredService, CancellationToken cancellationToken)
    {
        if (body.Code.Value is { Length: > 0 and <= CarrierService.CodeMaxLength } code
            && await services.AnyAsync(s => s.Code == code && s.Id != ignoredService, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "code", "The code has already been taken.");
        }

        if (shippingCarrierId.Value is { } carrierId && !await carriers.AnyAsync(c => c.Id == carrierId, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "shipping_carrier_id", "The selected shipping carrier id is invalid.");
        }
    }
}
