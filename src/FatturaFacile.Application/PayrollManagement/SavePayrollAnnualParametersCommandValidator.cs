// <copyright file="SavePayrollAnnualParametersCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates <see cref="SavePayrollAnnualParametersCommand"/>.</summary>
public sealed class SavePayrollAnnualParametersCommandValidator : AbstractValidator<SavePayrollAnnualParametersCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SavePayrollAnnualParametersCommandValidator"/> class.</summary>
    public SavePayrollAnnualParametersCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.Country.Length != 2 || !command.Country.All(char.IsAsciiLetter))
            {
                context.AddFailure("country", "The country field must be 2 letters.");
            }

            if (command.Year is < SavePayrollAnnualParametersCommand.MinimumYear or > SavePayrollAnnualParametersCommand.MaximumYear)
            {
                context.AddFailure("year", string.Create(CultureInfo.InvariantCulture, $"The year field must be between {SavePayrollAnnualParametersCommand.MinimumYear} and {SavePayrollAnnualParametersCommand.MaximumYear}."));
            }

            if (command.Parameters.Value is not { Count: > 0 } figures)
            {
                context.AddFailure("parameters", "The parameters field is required.");
            }
            else if (figures.Keys.Any(name => string.IsNullOrWhiteSpace(name) || name.Length > SavePayrollAnnualParametersCommand.MaximumNameLength))
            {
                context.AddFailure("parameters", string.Create(CultureInfo.InvariantCulture, $"The names of the parameters must have 1 to {SavePayrollAnnualParametersCommand.MaximumNameLength} characters."));
            }

            if (command.LegalReference.Value is { Length: > SavePayrollAnnualParametersCommand.MaximumReferenceLength })
            {
                context.AddFailure("legal_reference", "The legal reference field must not be greater than 255 characters.");
            }
        });
    }
}
