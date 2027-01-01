// <copyright file="SaveRtiUnitCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Validates a serialized unit.</summary>
public sealed class SaveRtiUnitCommandValidator : AbstractValidator<SaveRtiUnitCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveRtiUnitCommandValidator"/> class.</summary>
    public SaveRtiUnitCommandValidator()
    {
        _ = When(c => c.Id is null, () =>
        {
            _ = RuleFor(c => c.Input.RtiContainerTypeId).NotNull().OverridePropertyName("rti_container_type_id");
            _ = RuleFor(c => c.Input.SerialNumber).NotEmpty().OverridePropertyName("serial_number");
        });
        _ = RuleFor(c => c.Input.SerialNumber).MaximumLength(80).OverridePropertyName("serial_number");
        _ = RuleFor(c => c.Input.QrCode).MaximumLength(120).OverridePropertyName("qr_code");
        _ = RuleFor(c => c.Input.RfidEpc).MaximumLength(64).OverridePropertyName("rfid_epc");
        _ = RuleFor(c => c.Input.Notes).MaximumLength(2000).OverridePropertyName("notes");
    }
}
