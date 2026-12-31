// <copyright file="SaveAdrVehicleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DangerousGoods;
using FluentValidation;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Validates a vehicle profile.</summary>
public sealed class SaveAdrVehicleCommandValidator : AbstractValidator<SaveAdrVehicleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveAdrVehicleCommandValidator"/> class.</summary>
    public SaveAdrVehicleCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(SaveAdrVehicleCommand c, ValidationContext<SaveAdrVehicleCommand> context)
    {
        var check = new DangerousGoodsChecks<SaveAdrVehicleCommand>(context, c.Id is null);
        check.Text("license_plate", c.LicensePlate, 20, required: true);
        check.Text("tunnel_permit_category", c.TunnelPermitCategory, 1, required: false, v => AdrValues.TunnelCategories.Contains(v, StringComparer.Ordinal));
    }
}
