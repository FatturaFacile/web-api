// <copyright file="GetNoisyNeighborsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Observability;

/// <summary>Validates <see cref="GetNoisyNeighborsQuery"/>.</summary>
public sealed class GetNoisyNeighborsQueryValidator : AbstractValidator<GetNoisyNeighborsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetNoisyNeighborsQueryValidator"/> class.</summary>
    public GetNoisyNeighborsQueryValidator()
    {
        _ = RuleFor(r => r.Window).SetValidator(new ProfilerWindowValidator()).OverridePropertyName(string.Empty);
    }
}
