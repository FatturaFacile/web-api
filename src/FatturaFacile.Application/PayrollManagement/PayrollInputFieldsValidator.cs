// <copyright file="PayrollInputFieldsValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Checks the fields of a variable payroll input.</summary>
/// <typeparam name="T">The command type.</typeparam>
public abstract class PayrollInputFieldsValidator<T> : AbstractValidator<T>
    where T : PayrollInputFields
{
    /// <summary>Initializes a new instance of the <see cref="PayrollInputFieldsValidator{T}"/> class.</summary>
    protected PayrollInputFieldsValidator()
    {
        _ = RuleFor(c => c).Custom((fields, context) =>
        {
            if (fields.EmployeeId.Value is null)
            {
                context.AddFailure("employee_id", "The employee id field is required.");
            }

            if (string.IsNullOrWhiteSpace(fields.WageTypeCode.Value))
            {
                context.AddFailure("wage_type_code", "The wage type code field is required.");
            }
            else if (fields.WageTypeCode.Value.Length > PayrollInputFields.MaximumCodeLength)
            {
                context.AddFailure("wage_type_code", "The wage type code field must not be greater than 6 characters.");
            }

            if (fields.Year.HasValue)
            {
                PayrollPeriodRules.CheckYear(fields.Year.Value, context);
            }

            if (fields.Month.HasValue)
            {
                PayrollPeriodRules.CheckMonth(fields.Month.Value, context);
            }

            CheckFigure(fields.Quantity, "quantity", context);
            CheckFigure(fields.Rate, "rate", context);
            CheckFigure(fields.Amount, "amount", context);
            if (fields.Note.Value is { Length: > PayrollInputFields.MaximumNoteLength })
            {
                context.AddFailure("note", "The note field must not be greater than 255 characters.");
            }
        });
    }

    private static void CheckFigure(Optional<decimal?> figure, string field, ValidationContext<T> context)
    {
        if (!figure.HasValue)
        {
            return;
        }

        if (figure.Value is not { } value)
        {
            context.AddFailure(field, $"The {field} field must be a number.");
        }
        else if (Math.Abs(value) > PayrollInputFields.MaximumFigure)
        {
            context.AddFailure(field, $"The {field} field must not be greater than 1000000000.");
        }
    }
}
