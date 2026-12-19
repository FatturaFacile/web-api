// <copyright file="SavePayrollAgreementLevelCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates <see cref="SavePayrollAgreementLevelCommand"/>.</summary>
public sealed class SavePayrollAgreementLevelCommandValidator : AbstractValidator<SavePayrollAgreementLevelCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SavePayrollAgreementLevelCommandValidator"/> class.</summary>
    public SavePayrollAgreementLevelCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrEmpty(command.Level.Value))
            {
                context.AddFailure("level", "The level field is required.");
            }
            else if (command.Level.Value.Length > SavePayrollAgreementLevelCommand.MaximumLevelLength)
            {
                context.AddFailure("level", string.Create(CultureInfo.InvariantCulture, $"The level field must not be greater than {SavePayrollAgreementLevelCommand.MaximumLevelLength} characters."));
            }

            if (command.Description.Value is { Length: > SavePayrollAgreementLevelCommand.MaximumDescriptionLength })
            {
                context.AddFailure("description", string.Create(CultureInfo.InvariantCulture, $"The description field must not be greater than {SavePayrollAgreementLevelCommand.MaximumDescriptionLength} characters."));
            }

            if (command.MonthlyMinimum.Value is not { } minimum)
            {
                context.AddFailure("monthly_minimum", "The monthly minimum field is required.");
            }
            else if (minimum < 0m)
            {
                context.AddFailure("monthly_minimum", "The monthly minimum field must be at least 0.");
            }
        });
    }
}
