// <copyright file="GetArt36SettlementQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Validates <see cref="GetArt36SettlementQuery"/>.</summary>
public sealed class GetArt36SettlementQueryValidator : AbstractValidator<GetArt36SettlementQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetArt36SettlementQueryValidator"/> class.</summary>
    public GetArt36SettlementQueryValidator()
    {
        _ = RuleFor(q => q.Year).NotNull().OverridePropertyName("year").WithMessage("The year field is required.");
        _ = RuleFor(q => q.Year).InclusiveBetween(2000, 2100).OverridePropertyName("year");
        _ = RuleFor(q => q.PeriodType)
            .Must(type => string.Equals(type, Art36SettlementCalculator.Monthly, StringComparison.Ordinal)
                || string.Equals(type, Art36SettlementCalculator.Quarterly, StringComparison.Ordinal))
            .OverridePropertyName("period_type")
            .WithMessage("The selected period type is invalid.");
        _ = RuleFor(q => q.Period).NotNull().OverridePropertyName("period").WithMessage("The period field is required.");
        _ = RuleFor(q => q.Period).InclusiveBetween(1, 12).OverridePropertyName("period");
        _ = RuleFor(q => q.OpeningCredit).InclusiveBetween(0m, 9_999_999_999_999.99m).OverridePropertyName("opening_credit");
    }
}
