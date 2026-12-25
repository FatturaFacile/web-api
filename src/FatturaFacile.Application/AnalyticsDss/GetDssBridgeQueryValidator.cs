// <copyright file="GetDssBridgeQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Validates <see cref="GetDssBridgeQuery"/>.</summary>
public sealed class GetDssBridgeQueryValidator : AbstractValidator<GetDssBridgeQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetDssBridgeQueryValidator"/> class.</summary>
    /// <param name="filter">The filter validator.</param>
    public GetDssBridgeQueryValidator(DssFilterInputValidator filter)
    {
        _ = RuleFor(q => q.Filter).SetValidator(filter).OverridePropertyName(string.Empty);
    }
}
