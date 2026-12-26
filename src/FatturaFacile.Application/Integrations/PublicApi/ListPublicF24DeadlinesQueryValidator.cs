// <copyright file="ListPublicF24DeadlinesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Integrations.PublicApi;

/// <summary>Validates <see cref="ListPublicF24DeadlinesQuery"/>.</summary>
public sealed class ListPublicF24DeadlinesQueryValidator : AbstractValidator<ListPublicF24DeadlinesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListPublicF24DeadlinesQueryValidator"/> class.</summary>
    public ListPublicF24DeadlinesQueryValidator()
    {
        _ = RuleFor(q => q.DaysAhead).Must(v => v is null or (>= 1 and <= 365))
            .WithMessage("The days ahead field must be between 1 and 365.").OverridePropertyName("days_ahead");
    }
}
