// <copyright file="SaveSwissVatTaxCodeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Domain.SwissVat;
using FluentValidation;

namespace FatturaFacile.Application.SwissVat.Setup;

/// <summary>
/// Validates <see cref="SaveSwissVatTaxCodeCommand"/> with the rules of Laravel "StoreSwissVatTaxCodeRequest" (creation: the code,
/// name, rate type, rate, box and start day are required) and "UpdateSwissVatTaxCodeRequest" (update: a field that is sent cannot be
/// null, except the description, the sector and the end day). The end day against the start day of an update is checked by the
/// handler, against the stored one.
/// </summary>
public sealed class SaveSwissVatTaxCodeCommandValidator : AbstractValidator<SaveSwissVatTaxCodeCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SaveSwissVatTaxCodeCommandValidator"/> class.
    /// </summary>
    public SaveSwissVatTaxCodeCommandValidator()
    {
        _ = When(c => c.Id is null, () =>
            RuleFor(c => c.Code.Value)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("The code field is required.")
                .AtMost(SwissVatTaxCode.CodeMaxLength, "code")
                .OverridePropertyName("code"));
        Required(c => c.Name.HasValue, c => c.Name.Value, "name", SwissVatTaxCode.NameMaxLength);
        Required(c => c.AfcBox.HasValue, c => c.AfcBox.Value, "afc_box", SwissVatTaxCode.AfcBoxMaxLength);
        Vocabulary(c => c.RateType.HasValue, c => c.RateType.Value, "rate_type", SwissVatVocabulary.IsRateType);
        _ = When(c => c.ExemptionType.Value is not null || (c.Id is not null && c.ExemptionType.HasValue), () =>
            RuleFor(c => c.ExemptionType.Value)
                .Must(SwissVatVocabulary.IsExemptionType)
                .WithMessage("The selected exemption type is invalid.")
                .OverridePropertyName("exemption_type"));
        _ = When(c => c.Id is null || c.RatePercent.HasValue, () =>
            RuleFor(c => c.RatePercent.Value)
                .Cascade(CascadeMode.Stop)
                .NotNull()
                .WithMessage("The rate percent field is required.")
                .GreaterThanOrEqualTo(0m)
                .WithMessage("The rate percent field must be at least 0.")
                .LessThanOrEqualTo(100m)
                .WithMessage("The rate percent field must not be greater than 100.")
                .OverridePropertyName("rate_percent"));
        _ = When(c => c.Id is null || c.EffectiveFrom.HasValue, () =>
            RuleFor(c => c.EffectiveFrom.Value)
                .NotNull()
                .WithMessage("The effective from field is required.")
                .OverridePropertyName("effective_from"));
        _ = When(c => c.Id is null, () =>
            RuleFor(c => c.EffectiveTo.Value)
                .Must((command, end) => end is null || command.EffectiveFrom.Value is not { } start || end >= start)
                .WithMessage("The effective to field must be a date after or equal to effective from.")
                .OverridePropertyName("effective_to"));
        _ = RuleFor(c => c.Description.Value).AtMost(SwissVatTaxCode.DescriptionMaxLength, "description").OverridePropertyName("description");
        _ = RuleFor(c => c.SssSectorCode.Value).AtMost(SwissVatTaxCode.SectorCodeMaxLength, "sss sector code").OverridePropertyName("sss_sector_code");
        Flag(c => c.IsBezugsteuer, "is_bezugsteuer");
        Flag(c => c.IsInputTaxDeductible, "is_input_tax_deductible");
        Flag(c => c.IsActive, "is_active");
    }

    private void Required(Func<SaveSwissVatTaxCodeCommand, bool> sent, Func<SaveSwissVatTaxCodeCommand, string?> value, string field, int max)
    {
        var label = field.Replace('_', ' ');
        _ = When(c => c.Id is null || sent(c), () =>
            RuleFor(c => value(c))
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage($"The {label} field is required.")
                .AtMost(max, label)
                .OverridePropertyName(field));
    }

    private void Vocabulary(Func<SaveSwissVatTaxCodeCommand, bool> sent, Func<SaveSwissVatTaxCodeCommand, string?> value, string field, Func<string?, bool> isValid)
    {
        var label = field.Replace('_', ' ');
        _ = When(c => c.Id is null || sent(c), () =>
            RuleFor(c => value(c))
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage($"The {label} field is required.")
                .Must(isValid)
                .WithMessage($"The selected {label} is invalid.")
                .OverridePropertyName(field));
    }

    private void Flag(Func<SaveSwissVatTaxCodeCommand, Messaging.Optional<bool?>> property, string field)
    {
        _ = When(c => c.Id is not null && property(c).HasValue, () =>
            RuleFor(c => property(c).Value)
                .NotNull()
                .WithMessage($"The {field.Replace('_', ' ')} field must be true or false.")
                .OverridePropertyName(field));
    }
}
