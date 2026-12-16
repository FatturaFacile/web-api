// <copyright file="UpdateVlmDeviceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.VlmDevices;

/// <summary>
/// Validates <see cref="UpdateVlmDeviceCommand"/>.
/// </summary>
public sealed class UpdateVlmDeviceCommandValidator : AbstractValidator<UpdateVlmDeviceCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateVlmDeviceCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The checks that need the database.</param>
    public UpdateVlmDeviceCommandValidator(VlmDeviceLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) => VlmDeviceRules.Check(failures, command, creating: false));
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckUpdateAsync(failures, command, cancellationToken));
    }
}
