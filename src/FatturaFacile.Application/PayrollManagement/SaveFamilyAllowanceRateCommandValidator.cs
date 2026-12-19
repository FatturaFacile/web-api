// <copyright file="SaveFamilyAllowanceRateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Features.Payroll.Validators;
using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates <see cref="SaveFamilyAllowanceRateCommand"/>.</summary>
public sealed class SaveFamilyAllowanceRateCommandValidator : AbstractValidator<SaveFamilyAllowanceRateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveFamilyAllowanceRateCommandValidator"/> class.</summary>
    public SaveFamilyAllowanceRateCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrEmpty(command.Canton.Value))
            {
                context.AddFailure("canton", "The canton field is required.");
            }
            else if (!PayrollValidation.Cantons.Contains(command.Canton.Value, StringComparer.Ordinal))
            {
                context.AddFailure("canton", "The selected canton is invalid.");
            }

            if (command.ValidFrom.Value is null)
            {
                context.AddFailure("valid_from", "The valid from field is required.");
            }

            AtLeast(command.ChildAllowance.Value, "child_allowance", SaveFamilyAllowanceRateCommand.MinimumChildAllowance, context);
            AtLeast(command.EducationAllowance.Value, "education_allowance", SaveFamilyAllowanceRateCommand.MinimumEducationAllowance, context);
        });
    }

    private static void AtLeast(decimal? value, string field, decimal limit, ValidationContext<SaveFamilyAllowanceRateCommand> context)
    {
        if (value is not { } amount)
        {
            context.AddFailure(field, $"The {field.Replace('_', ' ')} field is required.");
        }
        else if (amount < limit)
        {
            context.AddFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {field.Replace('_', ' ')} field must be at least {limit:0}."));
        }
    }
}
