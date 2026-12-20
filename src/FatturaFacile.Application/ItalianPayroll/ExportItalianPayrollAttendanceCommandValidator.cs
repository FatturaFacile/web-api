// <copyright file="ExportItalianPayrollAttendanceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Domain.ItalianPayroll;
using FluentValidation;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Checks <see cref="ExportItalianPayrollAttendanceCommand"/>.</summary>
public sealed partial class ExportItalianPayrollAttendanceCommandValidator : AbstractValidator<ExportItalianPayrollAttendanceCommand>
{
    private const int CompanyCodeLength = 6;

    /// <summary>Initializes a new instance of the <see cref="ExportItalianPayrollAttendanceCommandValidator"/> class.</summary>
    public ExportItalianPayrollAttendanceCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            ItalianPayrollRules.RequiredIn(context, command.ConsultantFormat, "consultant_format", ItalianPayrollConsultantFormats.All);
            if (string.IsNullOrEmpty(command.CompanyCode))
            {
                context.AddFailure("company_code", "The company code field is required.");
            }
            else
            {
                if (command.CompanyCode.Length > CompanyCodeLength)
                {
                    context.AddFailure("company_code", $"The company code field must not be greater than {CompanyCodeLength} characters.");
                }

                if (!CodePattern.IsMatch(command.CompanyCode))
                {
                    context.AddFailure("company_code", "The company code field format is invalid.");
                }
            }
        });
    }

    [GeneratedRegex(@"\A[A-Za-z0-9]+\z", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex CodePattern { get; }
}
