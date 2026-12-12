// <copyright file="UpdateScannerDeviceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.ScannerDevices;

/// <summary>
/// Validates <see cref="UpdateScannerDeviceCommand"/>.
/// </summary>
public sealed class UpdateScannerDeviceCommandValidator : AbstractValidator<UpdateScannerDeviceCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateScannerDeviceCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The database checks.</param>
    public UpdateScannerDeviceCommandValidator(ScannerDeviceLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) =>
        {
            ScannerDeviceRules.Check(failures, command, registering: false);
            ScannerDeviceRules.CheckStatus(failures, command.Status);
        });
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckReferencesAsync(failures, command, cancellationToken));
    }
}
