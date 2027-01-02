// <copyright file="SubmitReimbursementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Reimbursements;

/// <summary>The rules of a new reimbursement.</summary>
public sealed class SubmitReimbursementCommandValidator : AbstractValidator<SubmitReimbursementCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SubmitReimbursementCommandValidator"/> class.</summary>
    public SubmitReimbursementCommandValidator()
    {
        _ = RuleFor(x => x.MemberId).NotNull().OverridePropertyName("member_id");
        _ = RuleFor(x => x.Kind)
            .Must(v => string.Equals(v, ReimbursementRules.Mileage, StringComparison.Ordinal) || string.Equals(v, ReimbursementRules.Expense, StringComparison.Ordinal))
            .WithMessage("The selected kind is not valid.")
            .OverridePropertyName("kind");
        _ = RuleFor(x => x.IncurredOn).NotNull().OverridePropertyName("incurred_on");
        _ = RuleFor(x => x.Description).NotEmpty().MaximumLength(500).OverridePropertyName("description");
        _ = RuleFor(x => x.Vehicle).MaximumLength(100).OverridePropertyName("vehicle");
        _ = RuleFor(x => x.Plate).MaximumLength(20).OverridePropertyName("plate");
        _ = RuleFor(x => x.DistanceKm).GreaterThanOrEqualTo(0m).PrecisionScale(9, 2, ignoreTrailingZeros: true).OverridePropertyName("distance_km");
        _ = RuleFor(x => x.UnitPrice).GreaterThanOrEqualTo(0m).PrecisionScale(8, 4, ignoreTrailingZeros: true).OverridePropertyName("unit_price");
        _ = RuleFor(x => x.Amount).GreaterThanOrEqualTo(0m).PrecisionScale(12, 2, ignoreTrailingZeros: true).OverridePropertyName("amount");
        _ = When(
            x => string.Equals(x.Kind, ReimbursementRules.Mileage, StringComparison.Ordinal),
            () =>
            {
                _ = RuleFor(x => x.Vehicle).NotEmpty().OverridePropertyName("vehicle");
                _ = RuleFor(x => x.Plate).NotEmpty().OverridePropertyName("plate");
                _ = RuleFor(x => x.DistanceKm).NotNull().OverridePropertyName("distance_km");
                _ = RuleFor(x => x.UnitPrice).NotNull().OverridePropertyName("unit_price");
            });
        _ = RuleFor(x => x.Amount)
            .NotNull()
            .When(x => string.Equals(x.Kind, ReimbursementRules.Expense, StringComparison.Ordinal))
            .OverridePropertyName("amount");
    }
}
