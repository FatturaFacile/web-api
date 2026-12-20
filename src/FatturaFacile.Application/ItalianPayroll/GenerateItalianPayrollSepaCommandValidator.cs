// <copyright file="GenerateItalianPayrollSepaCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Common.Validation;
using FluentValidation;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Checks <see cref="GenerateItalianPayrollSepaCommand"/>.</summary>
public sealed partial class GenerateItalianPayrollSepaCommandValidator : AbstractValidator<GenerateItalianPayrollSepaCommand>
{
    private const int NameLength = 70;
    private const int IbanLength = 34;

    /// <summary>Initializes a new instance of the <see cref="GenerateItalianPayrollSepaCommandValidator"/> class.</summary>
    /// <param name="clock">The clock.</param>
    public GenerateItalianPayrollSepaCommandValidator(IDateTimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrWhiteSpace(command.DebtorName))
            {
                context.AddFailure("debtor_name", "The debtor name field is required.");
            }
            else if (command.DebtorName.Length > NameLength)
            {
                context.AddFailure("debtor_name", $"The debtor name field must not be greater than {NameLength} characters.");
            }

            if (string.IsNullOrWhiteSpace(command.DebtorIban))
            {
                context.AddFailure("debtor_iban", "The debtor iban field is required.");
            }
            else if (command.DebtorIban.Length > IbanLength)
            {
                context.AddFailure("debtor_iban", $"The debtor iban field must not be greater than {IbanLength} characters.");
            }
            else if (!IbanValidator.IsValid(command.DebtorIban))
            {
                context.AddFailure("debtor_iban", "The debtor iban field must be a valid IBAN.");
            }

            if (!string.IsNullOrEmpty(command.DebtorBic) && !BicPattern.IsMatch(command.DebtorBic))
            {
                context.AddFailure("debtor_bic", "The debtor bic field format is invalid.");
            }

            if (command.ExecutionDate is not { } date)
            {
                context.AddFailure("execution_date", "The execution date field is required.");
            }
            else if (date < DateOnly.FromDateTime(clock.UtcNow))
            {
                context.AddFailure("execution_date", "The execution date field must be a date after or equal to today.");
            }
        });
    }

    [GeneratedRegex(@"\A[A-Za-z]{6}[A-Za-z0-9]{2}(?:[A-Za-z0-9]{3})?\z", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex BicPattern { get; }
}
