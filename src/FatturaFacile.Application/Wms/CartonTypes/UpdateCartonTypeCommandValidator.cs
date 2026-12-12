// <copyright file="UpdateCartonTypeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.CartonTypes;

/// <summary>
/// Validates <see cref="UpdateCartonTypeCommand"/>, worded like the Laravel "CartonTypeRequest" of a PUT.
/// </summary>
public sealed class UpdateCartonTypeCommandValidator : AbstractValidator<UpdateCartonTypeCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateCartonTypeCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The checks that need the database.</param>
    public UpdateCartonTypeCommandValidator(CartonTypeLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) => CartonTypeRules.Check(failures, command, creating: false));
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckAsync(failures, command, command.CartonTypeId, cancellationToken));
    }
}
