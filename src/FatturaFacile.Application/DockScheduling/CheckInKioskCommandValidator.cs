// <copyright file="CheckInKioskCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DockScheduling;
using FluentValidation;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>Validates <see cref="CheckInKioskCommand"/>.</summary>
public sealed class CheckInKioskCommandValidator : AbstractValidator<CheckInKioskCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CheckInKioskCommandValidator"/> class.</summary>
    public CheckInKioskCommandValidator()
    {
        _ = RuleFor(c => c.Input.QrCode).NotEmpty().When(c => string.IsNullOrEmpty(c.Input.Reference)).OverridePropertyName("qr_code");
        _ = RuleFor(c => c.Input.Plate).NotEmpty().When(c => !string.IsNullOrEmpty(c.Input.Reference)).OverridePropertyName("plate");
        _ = RuleFor(c => c.Input.QrCode).MaximumLength(80).OverridePropertyName("qr_code");
        _ = RuleFor(c => c.Input.Reference).MaximumLength(20).OverridePropertyName("reference");
        _ = RuleFor(c => c.Input.Plate).MaximumLength(20).OverridePropertyName("plate");
        _ = RuleFor(c => c.Input.Locale).NotEmpty().Must(l => l == null || DockStatuses.Languages.Contains(l, StringComparer.Ordinal)).OverridePropertyName("locale");
        _ = RuleFor(c => c.Input.SafetyRulesVersion).NotEmpty().MaximumLength(40).OverridePropertyName("safety_rules_version");
        _ = RuleFor(c => c.Input.SignatureData).NotEmpty().MaximumLength(400_000).OverridePropertyName("signature_data");
        _ = RuleFor(c => c.Input.Ppe).NotNull().OverridePropertyName("ppe");
        _ = RuleFor(c => c.Input.KioskId).MaximumLength(60).OverridePropertyName("kiosk_id");
    }
}
