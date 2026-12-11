// <copyright file="LookupWarrantyQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Repairs;

/// <summary>
/// Validates <see cref="LookupWarrantyQuery"/>.
/// </summary>
public sealed class LookupWarrantyQueryValidator : AbstractValidator<LookupWarrantyQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LookupWarrantyQueryValidator"/> class.
    /// </summary>
    public LookupWarrantyQueryValidator()
    {
        _ = RuleFor(q => q.SerialNumber.Value)
            .Must(v => !string.IsNullOrWhiteSpace(v))
            .WithMessage("The serial number field is required.")
            .OverridePropertyName("serial_number");
        this.MaxLength(q => q.SerialNumber.Value, "serial_number", StockSerialNumber.SerialNumberMaxLength);
    }
}
