// <copyright file="PreviewRunQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Validates a simulation.</summary>
public sealed class PreviewRunQueryValidator : AbstractValidator<PreviewRunQuery>
{
    /// <summary>Initializes a new instance of the <see cref="PreviewRunQueryValidator"/> class.</summary>
    public PreviewRunQueryValidator()
    {
        _ = RuleFor(c => c).Custom((query, context) => RunInputChecks.Validate(query.Input, context));
    }
}
