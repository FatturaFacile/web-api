// <copyright file="CreateChildcareActivityCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Childcare;

/// <summary>Validates <see cref="CreateChildcareActivityCommand"/>.</summary>
public sealed class CreateChildcareActivityCommandValidator : AbstractValidator<CreateChildcareActivityCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateChildcareActivityCommandValidator"/> class.</summary>
    public CreateChildcareActivityCommandValidator()
    {
        _ = RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        _ = RuleFor(x => x.Weekday).NotNull().InclusiveBetween(1, 7);
        _ = RuleFor(x => x.StartsAt).Must(value => ChildcareClock.TryParseTime(value, out _)).WithMessage("The time must have the format HH:mm.");
        _ = RuleFor(x => x.EndsAt).Must(value => ChildcareClock.TryParseTime(value, out _)).WithMessage("The time must have the format HH:mm.");
        _ = RuleFor(x => x.EndsAt).Must((x, end) => ChildcareTimeRules.EndsAfter(x.StartsAt, end)).WithMessage("The end time must follow the start time.");
        _ = RuleFor(x => x.Capacity).GreaterThanOrEqualTo(0);
        _ = RuleFor(x => x.MonthlyFee).InclusiveBetween(0m, 9_999_999_999.99m).PrecisionScale(12, 2, ignoreTrailingZeros: true);
        _ = RuleFor(x => x.TaxRate).InclusiveBetween(0m, 100m).PrecisionScale(5, 2, ignoreTrailingZeros: true);
    }
}
