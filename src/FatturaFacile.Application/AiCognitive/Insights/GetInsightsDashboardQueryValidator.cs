// <copyright file="GetInsightsDashboardQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiCognitive;
using FluentValidation;

namespace FatturaFacile.Application.AiCognitive.Insights;

/// <summary>
/// Validates <see cref="GetInsightsDashboardQuery"/> (the rules of the Laravel "AiListRequest" that apply to the dashboard).
/// </summary>
public sealed class GetInsightsDashboardQueryValidator : AbstractValidator<GetInsightsDashboardQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetInsightsDashboardQueryValidator"/> class.
    /// </summary>
    public GetInsightsDashboardQueryValidator()
    {
        _ = RuleFor(q => q.HorizonDays)
            .Must(text => GetInsightsDashboardQuery.TryParseHorizon(text, out _))
            .WithMessage($"The horizon days field must be an integer from {GetInsightsDashboardQuery.MinHorizonDays} to {GetInsightsDashboardQuery.MaxHorizonDays}.")
            .When(q => q.HorizonDays is not null)
            .OverridePropertyName("horizon_days");
        _ = RuleFor(q => q.Status)
            .Must(SuggestionStatuses.IsKnown)
            .WithMessage("The selected status is invalid.")
            .When(q => q.Status is not null)
            .OverridePropertyName("status");
        _ = RuleFor(q => q.Kind)
            .Must(SuggestionKinds.IsKnown)
            .WithMessage("The selected kind is invalid.")
            .When(q => q.Kind is not null)
            .OverridePropertyName("kind");
        _ = RuleFor(q => q.Priority)
            .Must(SuggestionPriorities.IsKnown)
            .WithMessage("The selected priority is invalid.")
            .When(q => q.Priority is not null)
            .OverridePropertyName("priority");
    }
}
