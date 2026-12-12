// <copyright file="CreateInventoryLandedCostCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.LandedCosts;

/// <summary>
/// Validates <see cref="CreateInventoryLandedCostCommand"/>.
/// </summary>
public sealed class CreateInventoryLandedCostCommandValidator : AbstractValidator<CreateInventoryLandedCostCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateInventoryLandedCostCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The database checks.</param>
    public CreateInventoryLandedCostCommandValidator(InventoryLandedCostLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) => InventoryLandedCostRules.Check(failures, command));
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckAsync(failures, command, cancellationToken));
    }
}
