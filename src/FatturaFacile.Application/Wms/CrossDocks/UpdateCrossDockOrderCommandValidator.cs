// <copyright file="UpdateCrossDockOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// Validates <see cref="UpdateCrossDockOrderCommand"/>.
/// </summary>
public sealed class UpdateCrossDockOrderCommandValidator : AbstractValidator<UpdateCrossDockOrderCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateCrossDockOrderCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The checks that need the database.</param>
    public UpdateCrossDockOrderCommandValidator(CrossDockLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) => CrossDockLookups.Check(failures, command, Presence.RequiredWhenSent));
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckReferencesAsync(failures, command, cancellationToken));
    }
}
