// <copyright file="PreviewBillingQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.RecurringContracts.Billing;

/// <summary>
/// Validates <see cref="PreviewBillingQuery"/>: the cutoff date, when sent, must be a "yyyy-MM-dd" date.
/// </summary>
public sealed class PreviewBillingQueryValidator : AbstractValidator<PreviewBillingQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PreviewBillingQueryValidator"/> class.
    /// </summary>
    public PreviewBillingQueryValidator()
    {
        _ = RuleFor(q => q.CutoffDate).Custom((cutoff, context) =>
        {
            if (!string.IsNullOrWhiteSpace(cutoff) && !DateOnly.TryParseExact(cutoff, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            {
                context.AddFailure(new ValidationFailure("cutoff_date", "The cutoff date field must be a valid date."));
            }
        });
    }
}
