// <copyright file="RecordRetailCashMovementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The rules of a drawer movement.</summary>
public sealed class RecordRetailCashMovementCommandValidator : AbstractValidator<RecordRetailCashMovementCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RecordRetailCashMovementCommandValidator"/> class.</summary>
    public RecordRetailCashMovementCommandValidator()
    {
        _ = RuleFor(c => c.Type)
            .Must(t => t is not null && RetailCashMovementTypes.All.Contains(t, StringComparer.Ordinal))
            .OverridePropertyName("type");
        _ = RuleFor(c => c.Amount).NotNull().GreaterThanOrEqualTo(0.01m).LessThanOrEqualTo(9_999_999m).OverridePropertyName("amount");
        _ = RuleFor(c => c.Reason).MaximumLength(190).OverridePropertyName("reason");
        _ = RuleFor(c => c.Reason)
            .NotEmpty()
            .When(c => string.Equals(c.Type, RetailCashMovementTypes.PayOut, StringComparison.Ordinal))
            .OverridePropertyName("reason");
    }
}
