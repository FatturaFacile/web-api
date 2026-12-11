// <copyright file="LookupStockSerialQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Inventory.Serials;

/// <summary>
/// Validates <see cref="LookupStockSerialQuery"/>: a record or a serial number text is needed.
/// </summary>
public sealed class LookupStockSerialQueryValidator : AbstractValidator<LookupStockSerialQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LookupStockSerialQueryValidator"/> class.
    /// </summary>
    public LookupStockSerialQueryValidator()
    {
        _ = RuleFor(q => q.SerialNumber.Value)
            .Must((query, text) => query.Id.Value is not null || !string.IsNullOrWhiteSpace(text))
            .WithMessage("serial_number or id is required.")
            .OverridePropertyName("serial_number");
    }
}
