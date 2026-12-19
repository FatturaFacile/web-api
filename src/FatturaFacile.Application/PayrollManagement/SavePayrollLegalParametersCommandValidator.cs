// <copyright file="SavePayrollLegalParametersCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Checks <see cref="SavePayrollLegalParametersCommand"/>.</summary>
public sealed class SavePayrollLegalParametersCommandValidator : AbstractValidator<SavePayrollLegalParametersCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SavePayrollLegalParametersCommandValidator"/> class.</summary>
    public SavePayrollLegalParametersCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.Year is < PayrollPeriodRules.MinimumYear or > PayrollPeriodRules.MaximumYear)
            {
                context.AddFailure("year", string.Create(CultureInfo.InvariantCulture, $"The year field must be between {PayrollPeriodRules.MinimumYear} and {PayrollPeriodRules.MaximumYear}."));
            }

            if (command.Parameters.Value is not { Count: > 0 } figures)
            {
                context.AddFailure("parameters", "The parameters field is required.");
            }
            else if (figures.Keys.Any(name => string.IsNullOrWhiteSpace(name) || name.Length > SavePayrollLegalParametersCommand.MaximumNameLength))
            {
                context.AddFailure("parameters", string.Create(CultureInfo.InvariantCulture, $"The names of the parameters must have 1 to {SavePayrollLegalParametersCommand.MaximumNameLength} characters."));
            }

            if (string.IsNullOrWhiteSpace(command.Source.Value))
            {
                context.AddFailure("source", "The source field is required.");
            }
            else if (command.Source.Value.Length < SavePayrollLegalParametersCommand.MinimumSourceLength)
            {
                context.AddFailure("source", "The source field must be at least 5 characters.");
            }
            else if (command.Source.Value.Length > SavePayrollLegalParametersCommand.MaximumSourceLength)
            {
                context.AddFailure("source", "The source field must not be greater than 2000 characters.");
            }
        });
    }
}
