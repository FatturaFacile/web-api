// <copyright file="UpdateScannerProfileCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.ScannerProfiles;

/// <summary>
/// Validates <see cref="UpdateScannerProfileCommand"/>.
/// </summary>
public sealed class UpdateScannerProfileCommandValidator : AbstractValidator<UpdateScannerProfileCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateScannerProfileCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The database checks.</param>
    public UpdateScannerProfileCommandValidator(ScannerProfileLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) => ScannerProfileRules.Check(failures, command, creating: false));
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckCodeAsync(failures, command.Code, command.ScannerProfileId, cancellationToken));
    }
}
