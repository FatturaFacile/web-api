// <copyright file="RecordFivePerMilleExpenseCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.FivePerMille;

/// <summary>Validates <see cref="RecordFivePerMilleExpenseCommand"/>.</summary>
public sealed class RecordFivePerMilleExpenseCommandValidator : AbstractValidator<RecordFivePerMilleExpenseCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RecordFivePerMilleExpenseCommandValidator"/> class.</summary>
    public RecordFivePerMilleExpenseCommandValidator()
    {
        _ = RuleFor(x => x.CategoryId).NotNull().OverridePropertyName("category_id");
        _ = RuleFor(x => x.IncurredOn).NotNull().OverridePropertyName("incurred_on");
        _ = RuleFor(x => x.Description).NotEmpty().MaximumLength(500).OverridePropertyName("description");
        _ = RuleFor(x => x.Amount).NotNull().GreaterThan(0m).PrecisionScale(14, 2, ignoreTrailingZeros: true).OverridePropertyName("amount");
    }
}
