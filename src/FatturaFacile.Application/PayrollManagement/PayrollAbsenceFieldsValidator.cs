// <copyright file="PayrollAbsenceFieldsValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates the fields of an absence.</summary>
/// <typeparam name="T">The request type.</typeparam>
public abstract class PayrollAbsenceFieldsValidator<T> : AbstractValidator<T>
    where T : PayrollAbsenceFields
{
    /// <summary>Initializes a new instance of the <see cref="PayrollAbsenceFieldsValidator{T}"/> class.</summary>
    protected PayrollAbsenceFieldsValidator()
    {
        _ = RuleFor(c => c).Custom((fields, context) =>
        {
            if (fields.EmployeeId.Value is null)
            {
                context.AddFailure("employee_id", "The employee id field is required.");
            }

            if (fields.AbsenceType.Value is not { } type)
            {
                context.AddFailure("absence_type", "The absence type field is required.");
            }
            else if (!PayrollAbsenceTypes.All.Contains(type, StringComparer.Ordinal))
            {
                context.AddFailure("absence_type", "The selected absence type is invalid.");
            }

            if (fields.StartDate.Value is null)
            {
                context.AddFailure("start_date", "The start date field is required.");
            }

            if (fields.EndDate.Value is not { } end)
            {
                context.AddFailure("end_date", "The end date field is required.");
            }
            else if (fields.StartDate.Value is { } start && end < start)
            {
                context.AddFailure("end_date", "The end date field must be a date after or equal to start date.");
            }

            if (fields.Percent.HasValue)
            {
                if (fields.Percent.Value is not { } percent)
                {
                    context.AddFailure("percent", "The percent field must be a number.");
                }
                else if (percent is < 1m or > 100m)
                {
                    context.AddFailure("percent", "The percent field must be between 1 and 100.");
                }
            }

            if (fields.Note.Value is { Length: > PayrollAbsenceFields.MaximumNoteLength })
            {
                context.AddFailure("note", "The note field must not be greater than 255 characters.");
            }
        });
    }
}
