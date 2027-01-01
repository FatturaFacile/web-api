// <copyright file="MoveCrmOpportunityCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FluentValidation;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Validates <see cref="MoveCrmOpportunityCommand"/>.</summary>
public sealed class MoveCrmOpportunityCommandValidator : AbstractValidator<MoveCrmOpportunityCommand>
{
    /// <summary>Initializes a new instance of the <see cref="MoveCrmOpportunityCommandValidator"/> class.</summary>
    public MoveCrmOpportunityCommandValidator()
    {
        _ = RuleFor(c => c.StageId).NotNull();
        _ = RuleFor(c => c.Position).GreaterThanOrEqualTo(0).When(c => c.Position is not null);
        _ = RuleFor(c => c.Probability).InclusiveBetween(0m, 100m).When(c => c.Probability is not null);
        _ = RuleFor(c => c.ForecastCategory).Must(v => v is null || CrmForecastCategories.All.Contains(v, StringComparer.Ordinal)).WithMessage("The forecast category is not valid.");
        _ = RuleFor(c => c.LossReasonCode).MaximumLength(50);
        _ = RuleFor(c => c.LossNotes).MaximumLength(2000);
        _ = RuleFor(c => c.Competitor).MaximumLength(150);
    }
}
