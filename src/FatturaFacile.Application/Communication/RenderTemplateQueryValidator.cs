// <copyright file="RenderTemplateQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Communication;

/// <summary>Validates <see cref="RenderTemplateQuery"/>.</summary>
public sealed class RenderTemplateQueryValidator : AbstractValidator<RenderTemplateQuery>
{
    /// <summary>Initializes a new instance of the <see cref="RenderTemplateQueryValidator"/> class.</summary>
    public RenderTemplateQueryValidator()
    {
        _ = RuleFor(q => q.Variables).Must(CommunicationRules.AreVariables).OverridePropertyName("variables").WithMessage("Variables are at most 50 short texts or numbers.");
    }
}
