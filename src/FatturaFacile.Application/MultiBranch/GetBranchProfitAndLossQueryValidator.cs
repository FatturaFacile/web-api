// <copyright file="GetBranchProfitAndLossQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Validates <see cref="GetBranchProfitAndLossQuery"/>.</summary>
public sealed class GetBranchProfitAndLossQueryValidator : AbstractValidator<GetBranchProfitAndLossQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetBranchProfitAndLossQueryValidator"/> class.</summary>
    public GetBranchProfitAndLossQueryValidator()
    {
        _ = RuleFor(q => q.From).NotNull().OverridePropertyName("from").WithMessage("The from field is required.");
        _ = RuleFor(q => q.To).NotNull().OverridePropertyName("to").WithMessage("The to field is required.");
        _ = RuleFor(q => q.To)
            .Must(static (query, to) => to is null || query.From is null || to >= query.From)
            .OverridePropertyName("to")
            .WithMessage("The to field must be a date after or equal to from.");
    }
}
