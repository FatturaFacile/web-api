// <copyright file="RecordFundMovementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Funds;

/// <summary>Validates <see cref="RecordFundMovementCommand"/>.</summary>
public sealed class RecordFundMovementCommandValidator : AbstractValidator<RecordFundMovementCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RecordFundMovementCommandValidator"/> class.</summary>
    /// <param name="timeProvider">The clock.</param>
    public RecordFundMovementCommandValidator(TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);
        _ = RuleFor(x => x.Direction)
            .Must(v => string.Equals(v, FundTypes.Inflow, StringComparison.Ordinal) || string.Equals(v, FundTypes.Outflow, StringComparison.Ordinal))
            .WithMessage("The selected direction is not valid.")
            .OverridePropertyName("direction");
        _ = RuleFor(x => x.Amount)
            .Must(v => v is > 0m && FundRules.IsStorableAmount(v.Value))
            .WithMessage("The amount must be positive with at most two decimals.")
            .OverridePropertyName("amount");
        _ = RuleFor(x => x.MovedOn)
            .NotNull()
            .Must(v => v is null || v <= DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime))
            .WithMessage("The date must not be in the future.")
            .OverridePropertyName("moved_on");
        _ = RuleFor(x => x.Description).NotEmpty().MaximumLength(500).OverridePropertyName("description");
    }
}
