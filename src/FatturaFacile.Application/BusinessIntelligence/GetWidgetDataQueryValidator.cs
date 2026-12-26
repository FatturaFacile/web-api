// <copyright file="GetWidgetDataQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Validates <see cref="GetWidgetDataQuery"/>.</summary>
public sealed class GetWidgetDataQueryValidator : AbstractValidator<GetWidgetDataQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetWidgetDataQueryValidator"/> class.</summary>
    public GetWidgetDataQueryValidator()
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
