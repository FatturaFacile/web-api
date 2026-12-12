// <copyright file="RegisterScannerDeviceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.ScannerDevices;

/// <summary>
/// Validates <see cref="RegisterScannerDeviceCommand"/>.
/// </summary>
public sealed class RegisterScannerDeviceCommandValidator : AbstractValidator<RegisterScannerDeviceCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RegisterScannerDeviceCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The database checks.</param>
    public RegisterScannerDeviceCommandValidator(ScannerDeviceLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) =>
        {
            ScannerDeviceRules.CheckDeviceUid(failures, command.DeviceUid);
            ScannerDeviceRules.Check(failures, command, registering: true);
        });
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckReferencesAsync(failures, command, cancellationToken));
    }
}
