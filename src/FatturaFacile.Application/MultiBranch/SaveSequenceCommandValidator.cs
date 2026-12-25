// <copyright file="SaveSequenceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MultiBranch;
using FluentValidation;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Validates <see cref="SaveSequenceCommand"/>; the rules of the jurisdiction are checked by the handler.</summary>
public sealed class SaveSequenceCommandValidator : AbstractValidator<SaveSequenceCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveSequenceCommandValidator"/> class.</summary>
    public SaveSequenceCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(SaveSequenceCommand command, ValidationContext<SaveSequenceCommand> context)
    {
        var creating = command.Id is null;
        if ((creating || command.BranchId.HasValue) && command.BranchId.Value is null)
        {
            context.AddFailure("branch_id", "The branch id field is required.");
        }

        MultiBranchChecks.Required(context, "document_type", command.DocumentType, 40, creating);
        MultiBranchChecks.OneOf(context, "document_type", command.DocumentType.Value, SequenceDocumentTypes.All);
        if ((creating || command.FiscalYear.HasValue) && command.FiscalYear.Value is null)
        {
            context.AddFailure("fiscal_year", "The fiscal year field is required.");
        }
        else if (command.FiscalYear.Value is < 2000 or > 2100)
        {
            context.AddFailure("fiscal_year", "The fiscal year field must be between 2000 and 2100.");
        }

        MultiBranchChecks.Required(context, "prefix_pattern", command.PrefixPattern, 120, creating);
        if (command.PaddingLength.Value is < 1 or > 12)
        {
            context.AddFailure("padding_length", "The padding length field must be between 1 and 12.");
        }

        MultiBranchChecks.Length(context, "sdi_series_code", command.SdiSeriesCode.Value, 20);
    }
}
