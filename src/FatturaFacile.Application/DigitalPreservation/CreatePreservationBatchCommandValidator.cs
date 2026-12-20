// <copyright file="CreatePreservationBatchCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DigitalPreservation;
using FatturaFacile.Domain.DocumentTrust;
using FluentValidation;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Validates <see cref="CreatePreservationBatchCommand"/>.</summary>
public sealed class CreatePreservationBatchCommandValidator : AbstractValidator<CreatePreservationBatchCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreatePreservationBatchCommandValidator"/> class.</summary>
    public CreatePreservationBatchCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrWhiteSpace(command.DocumentCategory))
            {
                context.AddFailure("document_category", "The document category field is required.");
            }
            else if (!PreservationDocumentClasses.All.Contains(command.DocumentCategory, StringComparer.Ordinal))
            {
                context.AddFailure("document_category", "The selected document category is invalid.");
            }

            if (command.PeriodFrom is null)
            {
                context.AddFailure("period_from", "The period from field is required.");
            }

            if (command.PeriodTo is null)
            {
                context.AddFailure("period_to", "The period to field is required.");
            }
            else if (command.PeriodFrom is { } from && command.PeriodTo < from)
            {
                context.AddFailure("period_to", "The period to field must be a date after or equal to period from.");
            }

            if (command.Jurisdiction is { } jurisdiction && !PreservationJurisdictions.All.Contains(jurisdiction, StringComparer.Ordinal))
            {
                context.AddFailure("jurisdiction", "The selected jurisdiction is invalid.");
            }
        });
    }
}
