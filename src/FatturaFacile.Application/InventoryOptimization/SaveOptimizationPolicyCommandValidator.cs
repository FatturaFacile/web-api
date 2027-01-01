// <copyright file="SaveOptimizationPolicyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;
using FluentValidation;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The save optimization policy command validator.</summary>
public sealed class SaveOptimizationPolicyCommandValidator : AbstractValidator<SaveOptimizationPolicyCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveOptimizationPolicyCommandValidator"/> class.</summary>
    public SaveOptimizationPolicyCommandValidator()
    {
        _ = RuleFor(c => c.AbcCriterion).Must(v => v is null || OptimizationVocabulary.AbcCriteria.Contains(v, StringComparer.Ordinal)).WithMessage("The selected abc criterion is invalid.");
        _ = RuleFor(c => c.AbcAPct).InclusiveBetween(1, 98);
        _ = RuleFor(c => c.AbcBPct).InclusiveBetween(1, 98);
        _ = RuleFor(c => c.AbcCPct).InclusiveBetween(0, 98);
        _ = RuleFor(c => c.AbcAPct)
            .Must((c, _) => new[] { c.AbcAPct, c.AbcBPct, c.AbcCPct }.Count(v => v is null) is 0 or 3)
            .WithMessage("The A, B and C shares must be sent together.");
        _ = RuleFor(c => c.LookbackMonths).InclusiveBetween(3, 36);
        _ = RuleFor(c => c.XyzXMaxCv).InclusiveBetween(0.01, 10);
        _ = RuleFor(c => c.XyzYMaxCv).LessThanOrEqualTo(20);
        _ = RuleFor(c => c.IntermittentZeroRatio).InclusiveBetween(0.1, 0.99);
        _ = RuleFor(c => c.CrostonAlpha).InclusiveBetween(0.1, 0.3);
        _ = RuleFor(c => c.ServiceLevels).Must(ServiceLevelRules.Valid).WithMessage("Service levels are given per quadrant, between 50 and 99.99.");
        _ = RuleFor(c => c.ExcessStockDays).InclusiveBetween(1, 730);
        _ = RuleFor(c => c.OrderingCost).InclusiveBetween(0m, 1_000_000m);
        _ = RuleFor(c => c.HoldingCostRatePct).InclusiveBetween(0m, 100m);
        _ = RuleFor(c => c.ReviewPeriodDays).InclusiveBetween(1, 365);
        _ = RuleFor(c => c.DefaultLeadTimeDays).InclusiveBetween(0, 365);
    }
}
