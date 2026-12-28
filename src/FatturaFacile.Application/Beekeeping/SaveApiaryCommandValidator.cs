// <copyright file="SaveApiaryCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FluentValidation;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Validates <see cref="SaveApiaryCommand"/>.
/// </summary>
public sealed class SaveApiaryCommandValidator : AbstractValidator<SaveApiaryCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SaveApiaryCommandValidator"/> class.
    /// </summary>
    public SaveApiaryCommandValidator()
    {
        _ = RuleFor(x => x.Code.Value)
            .NotEmpty().When(x => x.Id is null || x.Code.HasValue, ApplyConditionTo.CurrentValidator)
            .MaximumLength(40)
            .OverridePropertyName("code");
        _ = RuleFor(x => x.Name.Value)
            .NotEmpty().When(x => x.Id is null || x.Name.HasValue, ApplyConditionTo.CurrentValidator)
            .MaximumLength(200)
            .OverridePropertyName("name");
        _ = RuleFor(x => x.Country.Value)
            .Must(country => BeekeepingVocabulary.Countries.Contains(country, StringComparer.Ordinal))
            .When(x => x.Id is null || x.Country.HasValue)
            .OverridePropertyName("country")
            .WithMessage("The selected country is invalid.");
        _ = RuleFor(x => x.Municipality.Value).MaximumLength(120).OverridePropertyName("municipality");
        _ = RuleFor(x => x.ProvinceCanton.Value).MaximumLength(4).OverridePropertyName("province_canton");
        _ = RuleFor(x => x.RegistryCode.Value).MaximumLength(60).OverridePropertyName("registry_code");
        _ = RuleFor(x => x.ApiaryType.Value)
            .Must(type => BeekeepingVocabulary.ApiaryTypes.Contains(type, StringComparer.Ordinal))
            .When(x => x.ApiaryType.HasValue)
            .OverridePropertyName("apiary_type")
            .WithMessage("The selected apiary type is invalid.");
        _ = RuleFor(x => x.Latitude.Value).InclusiveBetween(-90m, 90m).OverridePropertyName("latitude");
        _ = RuleFor(x => x.Longitude.Value).InclusiveBetween(-180m, 180m).OverridePropertyName("longitude");
        _ = RuleFor(x => x.Latitude.Value)
            .NotNull()
            .When(x => x.Longitude.Value.HasValue)
            .OverridePropertyName("latitude")
            .WithMessage("The latitude field is required when longitude is present.");
        _ = RuleFor(x => x.Longitude.Value)
            .NotNull()
            .When(x => x.Latitude.Value.HasValue)
            .OverridePropertyName("longitude")
            .WithMessage("The longitude field is required when latitude is present.");
        _ = RuleFor(x => x.AltitudeM.Value).InclusiveBetween(-100, 5000).OverridePropertyName("altitude_m");
        _ = RuleFor(x => x.ForagingRadiusM.Value).InclusiveBetween(100, 10000).OverridePropertyName("foraging_radius_m");
        _ = RuleFor(x => x.FloraNotes.Value).MaximumLength(2000).OverridePropertyName("flora_notes");
        _ = RuleFor(x => x.BloomingCalendar.Value).MaximumLength(2000).OverridePropertyName("blooming_calendar");
        _ = RuleFor(x => x.WeatherNotes.Value).MaximumLength(2000).OverridePropertyName("weather_notes");
    }
}
