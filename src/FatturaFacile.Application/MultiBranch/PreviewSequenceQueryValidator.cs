// <copyright file="PreviewSequenceQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Validates <see cref="PreviewSequenceQuery"/>.</summary>
public sealed class PreviewSequenceQueryValidator : AbstractValidator<PreviewSequenceQuery>
{
    /// <summary>Initializes a new instance of the <see cref="PreviewSequenceQueryValidator"/> class.</summary>
    public PreviewSequenceQueryValidator()
    {
        _ = RuleFor(q => q.BranchId).NotNull().OverridePropertyName("branch_id").WithMessage("The branch id field is required.");
        _ = RuleFor(q => q.FiscalYear).InclusiveBetween(2000, 2100).OverridePropertyName("fiscal_year");
        _ = RuleFor(q => q.PrefixPattern).NotEmpty().OverridePropertyName("prefix_pattern").WithMessage("The prefix pattern field is required.");
        _ = RuleFor(q => q.PrefixPattern).MaximumLength(120).OverridePropertyName("prefix_pattern");
        _ = RuleFor(q => q.PaddingLength).InclusiveBetween(1, 12).OverridePropertyName("padding_length");
        _ = RuleFor(q => q.CurrentLastNumber).GreaterThanOrEqualTo(0).OverridePropertyName("current_last_number");
    }
}
