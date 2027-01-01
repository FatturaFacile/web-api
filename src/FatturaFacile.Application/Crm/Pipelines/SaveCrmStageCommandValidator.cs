// <copyright file="SaveCrmStageCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FluentValidation;

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>Validates <see cref="SaveCrmStageCommand"/>.</summary>
public sealed class SaveCrmStageCommandValidator : AbstractValidator<SaveCrmStageCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveCrmStageCommandValidator"/> class.</summary>
    public SaveCrmStageCommandValidator()
    {
        _ = RuleFor(c => c.Code.Value).NotEmpty().MaximumLength(50).Matches("^[a-z0-9_]+$").OverridePropertyName("code").When(c => c.Id is null);
        _ = RuleFor(c => c.Name.Value).NotEmpty().MaximumLength(100).OverridePropertyName("name").When(c => c.Id is null || c.Name.HasValue);
        _ = RuleFor(c => c.DefaultProbability.Value).NotNull().InclusiveBetween(0m, 100m).OverridePropertyName("default_probability").When(c => c.Id is null || c.DefaultProbability.HasValue);
        _ = RuleFor(c => c.ForecastCategory.Value).Must(v => v is null || CrmForecastCategories.All.Contains(v, StringComparer.Ordinal)).OverridePropertyName("forecast_category").WithMessage("The forecast category is not valid.");
        _ = RuleFor(c => c.Sequence.Value).GreaterThanOrEqualTo(0).OverridePropertyName("sequence").When(c => c.Sequence.Value is not null);
        _ = RuleFor(c => c.StaleDays.Value).GreaterThanOrEqualTo(0).OverridePropertyName("stale_days").When(c => c.StaleDays.Value is not null);
    }
}
