// <copyright file="SaveWageTypeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.Features.Payroll.Validators;
using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Checks <see cref="SaveWageTypeCommand"/>.</summary>
public sealed partial class SaveWageTypeCommandValidator : AbstractValidator<SaveWageTypeCommand>
{
    private const int NameLength = 255;
    private const int BoxLength = 10;

    /// <summary>Initializes a new instance of the <see cref="SaveWageTypeCommandValidator"/> class.</summary>
    public SaveWageTypeCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var code = command.Code.Value;
            if (string.IsNullOrEmpty(code))
            {
                context.AddFailure("code", "The code field is required.");
            }
            else if (!CodePattern.IsMatch(code))
            {
                context.AddFailure("code", "The code field format is invalid.");
            }

            var name = command.Name.Value;
            if (string.IsNullOrEmpty(name))
            {
                context.AddFailure("name", "The name field is required.");
            }
            else if (name.Length > NameLength)
            {
                context.AddFailure("name", "The name field must not be greater than 255 characters.");
            }

            var kind = command.Kind.Value;
            if (string.IsNullOrEmpty(kind))
            {
                context.AddFailure("kind", "The kind field is required.");
            }
            else if (!PayrollValidation.WageTypeKinds.Contains(kind, StringComparer.Ordinal))
            {
                context.AddFailure("kind", "The selected kind is invalid.");
            }

            if (command.CertificateBox.Value is { Length: > BoxLength })
            {
                context.AddFailure("certificate_box", "The certificate box field must not be greater than 10 characters.");
            }
        });
    }

    [GeneratedRegex("^[0-9A-Z]{1,6}$", RegexOptions.CultureInvariant, 1000)]
    private static partial Regex CodePattern { get; }
}
