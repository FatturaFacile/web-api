// <copyright file="PayrollAgreementFieldsValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates the fields of a collective agreement.</summary>
/// <typeparam name="T">The request type.</typeparam>
public abstract class PayrollAgreementFieldsValidator<T> : AbstractValidator<T>
    where T : PayrollAgreementFields
{
    private const int MaximumCodeLength = 30;
    private const int MaximumNameLength = 255;

    /// <summary>Initializes a new instance of the <see cref="PayrollAgreementFieldsValidator{T}"/> class.</summary>
    protected PayrollAgreementFieldsValidator()
    {
        _ = RuleFor(c => c).Custom((fields, context) =>
        {
            Text(fields.Code.Value, "code", MaximumCodeLength, context);
            Text(fields.Name.Value, "name", MaximumNameLength, context);
            Sometimes(fields.WeeklyHours.HasValue, fields.WeeklyHours.Value, "weekly_hours", 0m, 80m, context);
            SometimesWhole(fields.Installments.HasValue, fields.Installments.Value, "installments", 12m, 14m, context);
            SometimesWhole(fields.FourteenthMonth.HasValue, fields.FourteenthMonth.Value, "fourteenth_month", 1m, 12m, context);
            if (fields.EmployerInpsRatePercent.Value is { } rate)
            {
                Range(rate, "employer_inps_rate_percent", 0m, 100m, context);
            }
        });
    }

    private static void Text(string? value, string field, int maximum, ValidationContext<T> context)
    {
        if (string.IsNullOrEmpty(value))
        {
            context.AddFailure(field, $"The {field} field is required.");
        }
        else if (value.Length > maximum)
        {
            context.AddFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {field} field must not be greater than {maximum} characters."));
        }
    }

    private static void Sometimes(bool sent, decimal? value, string field, decimal minimum, decimal maximum, ValidationContext<T> context)
    {
        if (!sent)
        {
            return;
        }

        if (value is null)
        {
            context.AddFailure(field, $"The {field.Replace('_', ' ')} field must be a number.");
            return;
        }

        Range(value.Value, field, minimum, maximum, context);
    }

    private static void SometimesWhole(bool sent, int? value, string field, decimal minimum, decimal maximum, ValidationContext<T> context) =>
        Sometimes(sent, value, field, minimum, maximum, context);

    private static void Range(decimal value, string field, decimal minimum, decimal maximum, ValidationContext<T> context)
    {
        if (value < minimum || value > maximum)
        {
            context.AddFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {field.Replace('_', ' ')} field must be between {minimum:0.##} and {maximum:0.##}."));
        }
    }
}
