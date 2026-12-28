// <copyright file="GetDashboardDataQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Validates <see cref="GetDashboardDataQuery"/>.</summary>
public sealed class GetDashboardDataQueryValidator : AbstractValidator<GetDashboardDataQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetDashboardDataQueryValidator"/> class.</summary>
    public GetDashboardDataQueryValidator()
    {
        var view = new BiViewRequestValidator();
        _ = RuleFor(q => q.View).Custom((value, context) =>
        {
            foreach (var failure in view.Validate(value).Errors)
            {
                context.AddFailure(failure.PropertyName, failure.ErrorMessage);
            }
        });
    }
}
