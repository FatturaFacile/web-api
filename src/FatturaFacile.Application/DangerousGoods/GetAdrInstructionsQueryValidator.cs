// <copyright file="GetAdrInstructionsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DangerousGoods;
using FluentValidation;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Validates the language of the instructions in writing.</summary>
public sealed class GetAdrInstructionsQueryValidator : AbstractValidator<GetAdrInstructionsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetAdrInstructionsQueryValidator"/> class.</summary>
    public GetAdrInstructionsQueryValidator()
    {
        _ = RuleFor(q => q.Language).Must(l => l is null || AdrValues.Languages.Contains(l, StringComparer.Ordinal))
            .OverridePropertyName("language").WithMessage("The selected language is invalid.");
    }
}
