// <copyright file="RecordCollectionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Treasury.Collections;

/// <summary>Validates a receipt.</summary>
public sealed class RecordCollectionCommandValidator : AbstractValidator<RecordCollectionCommand>
{
    private const decimal MaxAmount = 9_999_999_999_999.99m;

    /// <summary>Initializes a new instance of the <see cref="RecordCollectionCommandValidator"/> class.</summary>
    public RecordCollectionCommandValidator()
    {
        _ = RuleFor(c => c.Amount)
            .NotNull().WithMessage("The amount field is required.")
            .GreaterThan(0m).WithMessage("The amount must be greater than zero.")
            .LessThanOrEqualTo(MaxAmount)
            .OverridePropertyName("amount");
    }
}
