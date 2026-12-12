// <copyright file="CreateScannerProfileCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.ScannerProfiles;

/// <summary>
/// Validates <see cref="CreateScannerProfileCommand"/>.
/// </summary>
public sealed class CreateScannerProfileCommandValidator : AbstractValidator<CreateScannerProfileCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateScannerProfileCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The database checks.</param>
    public CreateScannerProfileCommandValidator(ScannerProfileLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) => ScannerProfileRules.Check(failures, command, creating: true));
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckCodeAsync(failures, command.Code, profileId: null, cancellationToken));
    }
}
