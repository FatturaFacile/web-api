// <copyright file="GetConsolidatedReclassifiedQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Validates <see cref="GetConsolidatedReclassifiedQuery"/>: the scheme is required (an unknown one answers 404).
/// </summary>
public sealed class GetConsolidatedReclassifiedQueryValidator : AbstractValidator<GetConsolidatedReclassifiedQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetConsolidatedReclassifiedQueryValidator"/> class.
    /// </summary>
    public GetConsolidatedReclassifiedQueryValidator()
    {
        _ = RuleFor(q => q.SchemeId)
            .NotNull()
            .WithMessage("The scheme id field is required.")
            .OverridePropertyName("scheme_id");
    }
}
