// <copyright file="UpdateValuationItemCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// Validates <see cref="UpdateValuationItemCommand"/> (the legacy "UpdateItemValuationRequest").
/// </summary>
public sealed class UpdateValuationItemCommandValidator : AbstractValidator<UpdateValuationItemCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateValuationItemCommandValidator"/> class.
    /// </summary>
    public UpdateValuationItemCommandValidator()
    {
        this.OneOf(c => c.ValuationMethod.Value, "valuation_method", ValuationMethods.AcceptedInputs);
        this.NotNullWhenSent(c => c.StandardCost, "standard_cost", "a number");
        this.NotNullWhenSent(c => c.RevalueOnChange, "revalue_on_change", "true or false");
        this.Between(c => c.StandardCost.Value, "standard_cost", 0m, max: null);
        this.Between(c => c.WeightKg.Value, "weight_kg", 0m, max: null);
        this.Between(c => c.VolumeM3.Value, "volume_m3", 0m, max: null);
    }
}
