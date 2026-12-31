// <copyright file="LookupKioskBookingQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>Validates <see cref="LookupKioskBookingQuery"/>.</summary>
public sealed class LookupKioskBookingQueryValidator : AbstractValidator<LookupKioskBookingQuery>
{
    /// <summary>Initializes a new instance of the <see cref="LookupKioskBookingQueryValidator"/> class.</summary>
    public LookupKioskBookingQueryValidator()
    {
        _ = RuleFor(c => c.QrCode).NotEmpty().When(c => string.IsNullOrEmpty(c.Reference)).OverridePropertyName("qr_code");
        _ = RuleFor(c => c.Plate).NotEmpty().When(c => !string.IsNullOrEmpty(c.Reference)).OverridePropertyName("plate");
        _ = RuleFor(c => c.QrCode).MaximumLength(80).OverridePropertyName("qr_code");
        _ = RuleFor(c => c.Reference).MaximumLength(20).OverridePropertyName("reference");
        _ = RuleFor(c => c.Plate).MaximumLength(20).OverridePropertyName("plate");
    }
}
