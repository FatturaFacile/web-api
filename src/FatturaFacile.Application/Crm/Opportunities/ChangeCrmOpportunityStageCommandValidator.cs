// <copyright file="ChangeCrmOpportunityStageCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FluentValidation;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Validates <see cref="ChangeCrmOpportunityStageCommand"/>.</summary>
public sealed class ChangeCrmOpportunityStageCommandValidator : AbstractValidator<ChangeCrmOpportunityStageCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ChangeCrmOpportunityStageCommandValidator"/> class.</summary>
    public ChangeCrmOpportunityStageCommandValidator()
    {
        _ = RuleFor(c => c.TargetStageCode).NotEmpty().MaximumLength(50);
        _ = RuleFor(c => c.Amount).GreaterThanOrEqualTo(0m).When(c => c.Amount is not null);
        _ = RuleFor(c => c.Probability).InclusiveBetween(0m, 100m).When(c => c.Probability is not null);
        _ = RuleFor(c => c.ForecastCategory).Must(v => v is null || CrmForecastCategories.All.Contains(v, StringComparer.Ordinal)).WithMessage("The forecast category is not valid.");
        _ = RuleFor(c => c.WinLossReason).MaximumLength(255);
        _ = RuleFor(c => c.LossReasonCode).MaximumLength(50);
        _ = RuleFor(c => c.LossNotes).MaximumLength(2000);
        _ = RuleFor(c => c.Competitor).MaximumLength(150);
    }
}
