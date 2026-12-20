// <copyright file="ValidateItalianPayrollAttendanceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Checks <see cref="ValidateItalianPayrollAttendanceCommand"/>.</summary>
public sealed class ValidateItalianPayrollAttendanceCommandValidator : AbstractValidator<ValidateItalianPayrollAttendanceCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ValidateItalianPayrollAttendanceCommandValidator"/> class.</summary>
    public ValidateItalianPayrollAttendanceCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.FringeBenefits is null)
            {
                return;
            }

            for (var index = 0; index < command.FringeBenefits.Count; index++)
            {
                var item = command.FringeBenefits[index];
                if (item.EmployeeId is null)
                {
                    var key = ItalianPayrollRules.ItemKey("fringe_benefits", index, "employee_id");
                    context.AddFailure(key, $"The {ItalianPayrollRules.Label(key)} field is required.");
                }

                var amountKey = ItalianPayrollRules.ItemKey("fringe_benefits", index, "amount");
                if (item.Amount is not { } amount)
                {
                    context.AddFailure(amountKey, $"The {ItalianPayrollRules.Label(amountKey)} field is required.");
                }
                else if (amount < 0m)
                {
                    context.AddFailure(amountKey, $"The {ItalianPayrollRules.Label(amountKey)} field must be at least 0.");
                }
            }
        });
    }
}
