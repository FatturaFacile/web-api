// <copyright file="SaveCustomsTaricCodeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Catalog.CustomsTaric;

/// <summary>
/// Validates <see cref="SaveCustomsTaricCodeCommand"/> with the rules of Laravel "StoreCustomsTaricCodeRequest".
/// </summary>
public sealed class SaveCustomsTaricCodeCommandValidator : AbstractValidator<SaveCustomsTaricCodeCommand>
{
    private const int MeasureTypeMaxLength = 60;
    private const int MeasureAreaMaxLength = 20;
    private const int MeasureLegalBaseMaxLength = 120;

    private readonly IRepository<CustomsTaricCode> _codes;

    /// <summary>
    /// Initializes a new instance of the <see cref="SaveCustomsTaricCodeCommandValidator"/> class.
    /// </summary>
    /// <param name="codes">The tariff code repository.</param>
    public SaveCustomsTaricCodeCommandValidator(IRepository<CustomsTaricCode> codes)
    {
        _codes = codes;

        _ = When(c => c.Id is null || c.Code.HasValue, () =>
            RuleFor(c => c.Code.Value)
                .NotEmpty()
                .Must(TaricCodeLevels.IsValidCode)
                .WithMessage("The code field format is invalid.")
                .MustAsync(IsCodeAvailableAsync)
                .WithMessage("The code has already been taken.")
                .OverridePropertyName("code"));

        _ = When(c => c.Level.HasValue, () =>
            RuleFor(c => c.Level.Value)
                .Must(TaricCodeLevels.IsValid)
                .WithMessage("The selected level is invalid.")
                .OverridePropertyName("level"));

        _ = When(c => c.Chapter.HasValue, () =>
            RuleFor(c => c.Chapter.Value)
                .Must(TaricCodeLevels.IsValidChapter)
                .WithMessage("The chapter field must be exactly 2 digits.")
                .OverridePropertyName("chapter"));

        _ = When(c => c.Id is null || c.Description.HasValue, () =>
            RuleFor(c => c.Description.Value)
                .Must(description => description is { Count: > 0 })
                .WithMessage("The description field is required.")
                .OverridePropertyName("description"));

        _ = When(c => c.SupplementaryUnit.Value is not null, () =>
            RuleFor(c => c.SupplementaryUnit.Value)
                .MaximumLength(CustomsTaricCode.SupplementaryUnitMaxLength)
                .OverridePropertyName("supplementary_unit"));

        _ = When(c => c.IsActive.HasValue, () =>
            RuleFor(c => c.IsActive.Value)
                .NotNull()
                .WithMessage("The is active field must be true or false.")
                .OverridePropertyName("is_active"));

        _ = When(c => c.ValidTo.Value is not null, () =>
            RuleFor(c => c.ValidTo.Value)
                .Must((command, validTo) => command.ValidFrom.Value is { } validFrom && validTo >= validFrom)
                .WithMessage("The valid to field must be a date after or equal to valid from.")
                .OverridePropertyName("valid_to"));

        _ = When(c => c.DutyRatePercent.Value is not null, () =>
            RuleFor(c => c.DutyRatePercent.Value)
                .InclusiveBetween(0m, CustomsTaricCode.MaxDutyRatePercent)
                .OverridePropertyName("duty_rate_percent"));

        _ = When(c => c.DutySpecificAmount.Value is not null, () =>
        {
            _ = RuleFor(c => c.DutySpecificAmount.Value)
                .GreaterThanOrEqualTo(0m)
                .OverridePropertyName("duty_specific_amount");
            _ = RuleFor(c => c.DutySpecificCurrency.Value)
                .NotEmpty()
                .WithMessage("The duty specific currency field is required when duty specific amount is present.")
                .OverridePropertyName("duty_specific_currency");
        });

        _ = When(c => c.DutySpecificCurrency.Value is not null, () =>
            RuleFor(c => c.DutySpecificCurrency.Value)
                .Length(3)
                .OverridePropertyName("duty_specific_currency"));

        _ = When(c => c.DutySpecificUnit.Value is not null, () =>
            RuleFor(c => c.DutySpecificUnit.Value)
                .MaximumLength(CustomsTaricCode.DutyUnitMaxLength)
                .OverridePropertyName("duty_specific_unit"));

        _ = When(c => c.Measures.Value is not null, () =>
            RuleFor(c => c.Measures.Value)
                .Custom((measures, context) => ValidateMeasures(measures!, context)));
    }

    private static void ValidateMeasures(IReadOnlyList<TaricMeasureInput> measures, ValidationContext<SaveCustomsTaricCodeCommand> context)
    {
        for (var index = 0; index < measures.Count; index++)
        {
            var key = "measures." + index.ToString(CultureInfo.InvariantCulture);
            var measure = measures[index];
            if (string.IsNullOrWhiteSpace(measure.Type))
            {
                context.AddFailure(key + ".type", $"The {key}.type field is required when measures is present.");
            }
            else if (measure.Type.Length > MeasureTypeMaxLength)
            {
                context.AddFailure(key + ".type", $"The {key}.type field must not be greater than {MeasureTypeMaxLength} characters.");
            }

            if (measure.GeographicalArea?.Length > MeasureAreaMaxLength)
            {
                context.AddFailure(key + ".geographical_area", $"The {key}.geographical_area field must not be greater than {MeasureAreaMaxLength} characters.");
            }

            if (measure.RatePercent is < 0 or > CustomsTaricCode.MaxDutyRatePercent)
            {
                context.AddFailure(key + ".rate_percent", $"The {key}.rate_percent field must be between 0 and 1000.");
            }

            if (measure.LegalBase?.Length > MeasureLegalBaseMaxLength)
            {
                context.AddFailure(key + ".legal_base", $"The {key}.legal_base field must not be greater than {MeasureLegalBaseMaxLength} characters.");
            }
        }
    }

    private async Task<bool> IsCodeAvailableAsync(SaveCustomsTaricCodeCommand command, string? code, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return true;
        }

        var ignore = command.Id;
        return !await _codes.AnyAsync(c => c.Code == code && c.Id != ignore, cancellationToken).ConfigureAwait(false);
    }
}
