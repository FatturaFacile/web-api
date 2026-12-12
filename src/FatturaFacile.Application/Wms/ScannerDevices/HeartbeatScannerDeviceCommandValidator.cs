// <copyright file="HeartbeatScannerDeviceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.ScannerDevices;

/// <summary>
/// Validates <see cref="HeartbeatScannerDeviceCommand"/>.
/// </summary>
public sealed class HeartbeatScannerDeviceCommandValidator : AbstractValidator<HeartbeatScannerDeviceCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="HeartbeatScannerDeviceCommandValidator"/> class.
    /// </summary>
    public HeartbeatScannerDeviceCommandValidator()
    {
        this.Check((command, failures) => ScannerDeviceRules.CheckHeartbeat(failures, command));
    }
}
