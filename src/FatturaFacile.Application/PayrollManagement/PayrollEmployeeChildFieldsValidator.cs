// <copyright file="PayrollEmployeeChildFieldsValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates the fields of the child of an employee.</summary>
/// <typeparam name="T">The request type.</typeparam>
public abstract class PayrollEmployeeChildFieldsValidator<T> : AbstractValidator<T>
    where T : PayrollEmployeeChildFields
{
    private const int PregnancyMonths = 9;

    /// <summary>Initializes a new instance of the <see cref="PayrollEmployeeChildFieldsValidator{T}"/> class.</summary>
    /// <param name="clock">The clock.</param>
    protected PayrollEmployeeChildFieldsValidator(IDateTimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        _ = RuleFor(c => c).Custom((fields, context) =>
        {
            if (fields.EmployeeId.Value is null)
            {
                context.AddFailure("employee_id", "The employee id field is required.");
            }

            if (fields.FirstName.Value is not { } first || first.Length == 0)
            {
                context.AddFailure("first_name", "The first name field is required.");
            }
            else if (first.Length > PayrollEmployeeChildFields.MaximumNameLength)
            {
                context.AddFailure("first_name", "The first name field must not be greater than 100 characters.");
            }

            if (fields.LastName.Value is { Length: > PayrollEmployeeChildFields.MaximumNameLength })
            {
                context.AddFailure("last_name", "The last name field must not be greater than 100 characters.");
            }

            if (fields.DateOfBirth.Value is not { } birth)
            {
                context.AddFailure("date_of_birth", "The date of birth field is required.");
            }
            else if (birth > Latest(clock))
            {
                context.AddFailure("date_of_birth", "The date of birth field must be a date before or equal to " + Latest(clock).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ".");
            }

            Flag(fields.InEducation, "in_education", context);
            Flag(fields.AllowanceEligible, "allowance_eligible", context);
        });
    }

    private static DateOnly Latest(IDateTimeProvider clock) => DateOnly.FromDateTime(clock.UtcNow).AddMonths(PregnancyMonths);

    private static void Flag(Optional<bool?> value, string field, ValidationContext<T> context)
    {
        if (value.HasValue && value.Value is null)
        {
            context.AddFailure(field, $"The {field.Replace('_', ' ')} field must be true or false.");
        }
    }
}
