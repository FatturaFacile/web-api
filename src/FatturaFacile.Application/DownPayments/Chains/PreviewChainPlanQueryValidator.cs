// <copyright file="PreviewChainPlanQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DownPayments.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.DownPayments.Chains;

/// <summary>
/// Validates <see cref="PreviewChainPlanQuery"/> (Laravel "PreviewPlanRequest").
/// </summary>
public sealed class PreviewChainPlanQueryValidator : AbstractValidator<PreviewChainPlanQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PreviewChainPlanQueryValidator"/> class.
    /// </summary>
    public PreviewChainPlanQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            var failures = new List<ValidationFailure>();
            ChainPlanRules.Check(failures, query.Plan);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
