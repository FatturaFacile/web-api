// <copyright file="UpdatePickingCartCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.PickingCarts;

/// <summary>
/// Validates <see cref="UpdatePickingCartCommand"/>.
/// </summary>
public sealed class UpdatePickingCartCommandValidator : AbstractValidator<UpdatePickingCartCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdatePickingCartCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The database checks.</param>
    public UpdatePickingCartCommandValidator(PickingCartLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) => PickingCartRules.Check(failures, command, creating: false));
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckUniqueAsync(failures, command, command.PickingCartId, cancellationToken));
    }
}
