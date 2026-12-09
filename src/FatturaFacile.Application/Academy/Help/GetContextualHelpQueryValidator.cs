// <copyright file="GetContextualHelpQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Common;
using FluentValidation;

namespace FatturaFacile.Application.Academy.Help;

/// <summary>
/// Validates <see cref="GetContextualHelpQuery"/> (Laravel "ContextualHelpRequest").
/// </summary>
public sealed class GetContextualHelpQueryValidator : AcademyLocaleValidator<GetContextualHelpQuery>
{
    /// <summary>The maximum length of a route.</summary>
    public const int RouteMaxLength = 255;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetContextualHelpQueryValidator"/> class.
    /// </summary>
    public GetContextualHelpQueryValidator()
    {
        _ = RuleFor(q => q.Route)
            .Must(route => !string.IsNullOrWhiteSpace(route))
            .WithMessage("The route field is required.")
            .OverridePropertyName("route");
        _ = RuleFor(q => q.Route)
            .Must(route => route is null || route.Trim().Length <= RouteMaxLength)
            .WithMessage("The route field must not be greater than 255 characters.")
            .OverridePropertyName("route");
    }
}
