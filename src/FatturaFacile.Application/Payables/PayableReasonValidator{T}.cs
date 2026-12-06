// <copyright file="PayableReasonValidator{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FluentValidation;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The "reason" rule shared by the holds and the decisions of the supplier ledger: a text of 3 to 1000 characters, required or
/// optional.
/// </summary>
/// <typeparam name="T">The validated command.</typeparam>
public abstract class PayableReasonValidator<T> : AbstractValidator<T>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PayableReasonValidator{T}"/> class.
    /// </summary>
    /// <param name="reason">Reads the reason.</param>
    /// <param name="required">Whether the reason must be given.</param>
    protected PayableReasonValidator(Expression<Func<T, string?>> reason, bool required)
    {
        ArgumentNullException.ThrowIfNull(reason);
        if (required)
        {
            _ = RuleFor(reason)
                .NotEmpty()
                .WithMessage("The reason field is required.")
                .OverridePropertyName("reason");
        }

        _ = RuleFor(reason)
            .MinimumLength(PayableRuleLimits.ReasonMinLength)
            .WithMessage("The reason field must be at least 3 characters.")
            .OverridePropertyName("reason");
        _ = RuleFor(reason)
            .MaximumLength(PayableRuleLimits.ReasonMaxLength)
            .WithMessage("The reason field must not be greater than 1000 characters.")
            .OverridePropertyName("reason");
    }
}
