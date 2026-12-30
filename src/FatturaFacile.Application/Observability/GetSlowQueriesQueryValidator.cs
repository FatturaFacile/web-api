// <copyright file="GetSlowQueriesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Observability;

/// <summary>Validates <see cref="GetSlowQueriesQuery"/>.</summary>
public sealed class GetSlowQueriesQueryValidator : AbstractValidator<GetSlowQueriesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetSlowQueriesQueryValidator"/> class.</summary>
    public GetSlowQueriesQueryValidator()
    {
        _ = RuleFor(r => r.Window).SetValidator(new ProfilerWindowValidator()).OverridePropertyName(string.Empty);
    }
}
