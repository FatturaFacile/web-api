// <copyright file="AllocateNumberCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MultiBranch;
using FluentValidation;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Validates <see cref="AllocateNumberCommand"/>.</summary>
public sealed class AllocateNumberCommandValidator : AbstractValidator<AllocateNumberCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AllocateNumberCommandValidator"/> class.</summary>
    public AllocateNumberCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(AllocateNumberCommand command, ValidationContext<AllocateNumberCommand> context)
    {
        if (command.SequenceId is null)
        {
            if (command.BranchId is null)
            {
                context.AddFailure("sequence_id", "The sequence id field is required when branch id is not present.");
                context.AddFailure("branch_id", "The branch id field is required when sequence id is not present.");
            }

            if (command.DocumentType is null)
            {
                context.AddFailure("document_type", "The document type field is required when sequence id is not present.");
            }
        }

        MultiBranchChecks.OneOf(context, "document_type", command.DocumentType, SequenceDocumentTypes.All);
        if (command.FiscalYear is < 2000 or > 2100)
        {
            context.AddFailure("fiscal_year", "The fiscal year field must be between 2000 and 2100.");
        }

        if (command.DocumentDate is null)
        {
            context.AddFailure("document_date", "The document date field is required.");
        }
    }
}
