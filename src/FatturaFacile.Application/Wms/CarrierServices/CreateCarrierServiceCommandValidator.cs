// <copyright file="CreateCarrierServiceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.CarrierServices;

/// <summary>
/// Validates <see cref="CreateCarrierServiceCommand"/>, worded like the Laravel "CarrierServiceRequest".
/// </summary>
public sealed class CreateCarrierServiceCommandValidator : AbstractValidator<CreateCarrierServiceCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateCarrierServiceCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The checks that need the database.</param>
    public CreateCarrierServiceCommandValidator(CarrierServiceLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "shipping_carrier_id", command.ShippingCarrierId, Presence.Required);
            CarrierServiceRules.Check(failures, command, creating: true);
        });
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckAsync(failures, command, command.ShippingCarrierId, ignoredService: null, cancellationToken));
    }
}
