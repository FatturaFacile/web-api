// <copyright file="SealJournalBookCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Validates <see cref="SealJournalBookCommand"/>.</summary>
public sealed class SealJournalBookCommandValidator : AbstractValidator<SealJournalBookCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SealJournalBookCommandValidator"/> class.</summary>
    public SealJournalBookCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.FiscalYearId is null)
            {
                context.AddFailure("fiscal_year_id", "The fiscal year id field is required.");
            }
            else if (command.FiscalYearId == Guid.Empty)
            {
                context.AddFailure("fiscal_year_id", "The fiscal year id field must be a valid UUID.");
            }

            if (command.From is { } from && command.To is { } to && to < from)
            {
                context.AddFailure("to", "The to field must be a date after or equal to from.");
            }

            if (command.FolderId == Guid.Empty)
            {
                context.AddFailure("folder_id", "The folder id field must be a valid UUID.");
            }

            if (command.PackageId == Guid.Empty)
            {
                context.AddFailure("package_id", "The package id field must be a valid UUID.");
            }
        });
    }
}
