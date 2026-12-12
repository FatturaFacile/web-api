// <copyright file="CreateCartonTypeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.CartonTypes;

/// <summary>
/// Validates <see cref="CreateCartonTypeCommand"/>, worded like the Laravel "CartonTypeRequest".
/// </summary>
public sealed class CreateCartonTypeCommandValidator : AbstractValidator<CreateCartonTypeCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateCartonTypeCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The checks that need the database.</param>
    public CreateCartonTypeCommandValidator(CartonTypeLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) => CartonTypeRules.Check(failures, command, creating: true));
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckAsync(failures, command, ignoredCarton: null, cancellationToken));
    }
}
