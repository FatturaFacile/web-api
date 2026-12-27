// <copyright file="GetSlowEndpointsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Observability;

/// <summary>Validates <see cref="GetSlowEndpointsQuery"/>.</summary>
public sealed class GetSlowEndpointsQueryValidator : AbstractValidator<GetSlowEndpointsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetSlowEndpointsQueryValidator"/> class.</summary>
    public GetSlowEndpointsQueryValidator()
    {
        _ = RuleFor(r => r.Window).SetValidator(new ProfilerWindowValidator()).OverridePropertyName(string.Empty);
    }
}
