// <copyright file="UpdateIntercompanySettingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FluentValidation;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Validates <see cref="UpdateIntercompanySettingsCommand"/>.
/// </summary>
public sealed class UpdateIntercompanySettingsCommandValidator : AbstractValidator<UpdateIntercompanySettingsCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateIntercompanySettingsCommandValidator"/> class.
    /// </summary>
    public UpdateIntercompanySettingsCommandValidator()
    {
        _ = RuleFor(c => c.MirrorMode)
            .NotNull().WithMessage("The mirror mode field is required.")
            .Must(v => v is null || IntercompanyVocabulary.MirrorModes.Contains(v, StringComparer.Ordinal)).WithMessage("The selected mirror mode is invalid.")
            .OverridePropertyName("mirror_mode");
        _ = RuleFor(c => c.AutoMirror)
            .NotNull().WithMessage("The auto mirror field is required.")
            .OverridePropertyName("auto_mirror");
        _ = RuleFor(c => c.SyncPayments)
            .NotNull().WithMessage("The sync payments field is required.")
            .OverridePropertyName("sync_payments");
        _ = RuleFor(c => c.NettingEnabled)
            .NotNull().WithMessage("The netting enabled field is required.")
            .OverridePropertyName("netting_enabled");
        _ = RuleFor(c => c.AmountTolerance)
            .NotNull().WithMessage("The amount tolerance field is required.")
            .Must(v => v is null or (>= 0m and <= 1_000_000m)).WithMessage("The amount tolerance field must be between 0 and 1000000.")
            .OverridePropertyName("amount_tolerance");
        _ = RuleFor(c => c.DateToleranceDays)
            .NotNull().WithMessage("The date tolerance days field is required.")
            .Must(v => v is null or (>= 0 and <= 90)).WithMessage("The date tolerance days field must be between 0 and 90.")
            .OverridePropertyName("date_tolerance_days");
        _ = RuleFor(c => c.DefaultStandard)
            .NotNull().WithMessage("The default standard field is required.")
            .Must(v => v is null || IntercompanyVocabulary.Standards.Contains(v, StringComparer.Ordinal)).WithMessage("The selected default standard is invalid.")
            .OverridePropertyName("default_standard");
    }
}
