// <copyright file="GetPaymentScheduleQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Catalog.PaymentTerms;

/// <summary>
/// Validates <see cref="GetPaymentScheduleQuery"/>: the amount is required and greater than zero.
/// </summary>
public sealed class GetPaymentScheduleQueryValidator : AbstractValidator<GetPaymentScheduleQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetPaymentScheduleQueryValidator"/> class.
    /// </summary>
    public GetPaymentScheduleQueryValidator()
    {
        _ = RuleFor(q => q.Amount.Value)
            .NotNull()
            .WithMessage("The amount field is required.")
            .Must(amount => amount is null or > 0)
            .WithMessage("The amount field must be greater than 0.")
            .OverridePropertyName("amount");
    }
}
