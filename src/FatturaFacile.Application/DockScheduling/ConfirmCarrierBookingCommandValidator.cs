// <copyright file="ConfirmCarrierBookingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DockScheduling;
using FluentValidation;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>Validates <see cref="ConfirmCarrierBookingCommand"/>.</summary>
public sealed class ConfirmCarrierBookingCommandValidator : AbstractValidator<ConfirmCarrierBookingCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ConfirmCarrierBookingCommandValidator"/> class.</summary>
    public ConfirmCarrierBookingCommandValidator()
    {
        _ = RuleFor(c => c.Input.SlotStart).NotNull().OverridePropertyName("slot_start");
        _ = RuleFor(c => c.Input.TractorPlate).NotEmpty().MaximumLength(20).OverridePropertyName("tractor_plate");
        _ = RuleFor(c => c.Input.TrailerPlate).MaximumLength(20).OverridePropertyName("trailer_plate");
        _ = RuleFor(c => c.Input.DriverName).NotEmpty().MaximumLength(120).OverridePropertyName("driver_name");
        _ = RuleFor(c => c.Input.DriverPhone).NotEmpty().MaximumLength(40).OverridePropertyName("driver_phone");
        _ = RuleFor(c => c.Input.DriverEmail).EmailAddress().MaximumLength(160).OverridePropertyName("driver_email");
        _ = RuleFor(c => c.Input.CarrierCompanyName).MaximumLength(160).OverridePropertyName("carrier_company_name");
        _ = RuleFor(c => c.Input.DriverLanguage).NotEmpty().Must(l => l == null || DockStatuses.Languages.Contains(l, StringComparer.Ordinal)).OverridePropertyName("driver_language");
    }
}
