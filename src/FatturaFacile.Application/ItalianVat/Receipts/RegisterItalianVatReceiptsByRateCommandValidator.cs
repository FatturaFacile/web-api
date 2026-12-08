// <copyright file="RegisterItalianVatReceiptsByRateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.ItalianVat.Registers;
using FluentValidation;

namespace FatturaFacile.Application.ItalianVat.Receipts;

/// <summary>
/// Validates <see cref="RegisterItalianVatReceiptsByRateCommand"/>.
/// </summary>
public sealed class RegisterItalianVatReceiptsByRateCommandValidator : AbstractValidator<RegisterItalianVatReceiptsByRateCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RegisterItalianVatReceiptsByRateCommandValidator"/> class.
    /// </summary>
    public RegisterItalianVatReceiptsByRateCommandValidator()
    {
        _ = RuleFor(c => c.EntryDate).NotNull().WithMessage("The entry date field is required.").OverridePropertyName("entry_date");
        _ = RuleFor(c => c.Lines).Custom((lines, context) =>
        {
            if (lines is null || lines.Count == 0)
            {
                context.AddFailure("lines", "The lines field is required.");
                return;
            }

            for (var index = 0; index < lines.Count; index++)
            {
                var line = lines[index];
                var prefix = string.Create(CultureInfo.InvariantCulture, $"lines.{index}.");
                if (line.Rate is not (>= 0m and <= 100m))
                {
                    context.AddFailure(prefix + "rate", "The rate field is required and must be between 0 and 100.");
                }

                if (line.Gross is not (> 0m and <= RecordItalianVatEntryCommandValidator.MaxAmount))
                {
                    context.AddFailure(prefix + "gross", "The gross field is required and must be greater than 0.");
                }

                if (line.Nature is { Length: > 6 })
                {
                    context.AddFailure(prefix + "nature", "The nature field must not be greater than 6 characters.");
                }
            }
        });
    }
}
