// <copyright file="PreviewInventoryLandedCostQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.LandedCosts;

/// <summary>
/// Validates <see cref="PreviewInventoryLandedCostQuery"/>.
/// </summary>
public sealed class PreviewInventoryLandedCostQueryValidator : AbstractValidator<PreviewInventoryLandedCostQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PreviewInventoryLandedCostQueryValidator"/> class.
    /// </summary>
    /// <param name="lookups">The database checks.</param>
    public PreviewInventoryLandedCostQueryValidator(InventoryLandedCostLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((query, failures) => InventoryLandedCostRules.Check(failures, query));
        this.CheckLookups((query, failures, cancellationToken) => lookups.CheckAsync(failures, query, cancellationToken));
    }
}
