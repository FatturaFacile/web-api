// <copyright file="ListInventoryPeriodClosingsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Periods;

/// <summary>
/// Validates <see cref="ListInventoryPeriodClosingsQuery"/>.
/// </summary>
public sealed class ListInventoryPeriodClosingsQueryValidator : AbstractValidator<ListInventoryPeriodClosingsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListInventoryPeriodClosingsQueryValidator"/> class.
    /// </summary>
    public ListInventoryPeriodClosingsQueryValidator()
    {
        _ = RuleFor(q => q.Period)
            .Must(p => p is null || InventoryPeriodRules.IsValid(p))
            .WithMessage($"The {InventoryRules.Label("period")} field format is invalid.")
            .OverridePropertyName("period");
        this.OneOf(q => q.Status, "status", InventoryPeriodRules.Statuses);
    }
}
