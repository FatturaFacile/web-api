// <copyright file="UpdateCarrierServiceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.CarrierServices;

/// <summary>
/// Validates <see cref="UpdateCarrierServiceCommand"/>, worded like the Laravel "CarrierServiceRequest" of a PUT.
/// </summary>
public sealed class UpdateCarrierServiceCommandValidator : AbstractValidator<UpdateCarrierServiceCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateCarrierServiceCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The checks that need the database.</param>
    public UpdateCarrierServiceCommandValidator(CarrierServiceLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) => CarrierServiceRules.Check(failures, command, creating: false));
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckAsync(failures, command, default, command.CarrierServiceId, cancellationToken));
    }
}
