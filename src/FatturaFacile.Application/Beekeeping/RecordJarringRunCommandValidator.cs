// <copyright file="RecordJarringRunCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Beekeeping;
using FluentValidation;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Validates <see cref="RecordJarringRunCommand"/>.
/// </summary>
public sealed class RecordJarringRunCommandValidator : AbstractValidator<RecordJarringRunCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RecordJarringRunCommandValidator"/> class.
    /// </summary>
    /// <param name="clock">The clock.</param>
    public RecordJarringRunCommandValidator(IDateTimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        _ = RuleFor(x => x.JarredOn).NotNull().OverridePropertyName("jarred_on").WithMessage("The jarred on field is required.");
        _ = RuleFor(x => x.JarredOn)
            .Must(day => day <= DateOnly.FromDateTime(clock.UtcNow))
            .When(x => x.JarredOn is not null)
            .OverridePropertyName("jarred_on")
            .WithMessage("The jarred on field must be a date before or equal to today.");
        _ = RuleFor(x => x.JarFormatG)
            .Must(value => value is { } format && BeekeepingVocabulary.JarFormatsG.Contains(format))
            .OverridePropertyName("jar_format_g")
            .WithMessage("The selected jar format g is invalid.");
        _ = RuleFor(x => x.JarsCount).NotNull().OverridePropertyName("jars_count").WithMessage("The jars count field is required.");
        _ = RuleFor(x => x.JarsCount).InclusiveBetween(1, 100000).OverridePropertyName("jars_count");
        _ = RuleFor(x => x.OriginCountry)
            .Must(value => BeekeepingVocabulary.Countries.Contains(value, StringComparer.Ordinal))
            .When(x => x.OriginCountry is not null)
            .OverridePropertyName("origin_country")
            .WithMessage("The selected origin country is invalid.");
        _ = RuleFor(x => x.JarProductId)
            .NotNull()
            .When(x => x.WarehouseId is not null)
            .OverridePropertyName("jar_product_id")
            .WithMessage("The jar product id field is required when warehouse id is present.");
    }
}
