// <copyright file="PreserveDocumentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentTrust;
using FluentValidation;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Validates <see cref="PreserveDocumentCommand"/>.</summary>
public sealed class PreserveDocumentCommandValidator : AbstractValidator<PreserveDocumentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="PreserveDocumentCommandValidator"/> class.</summary>
    public PreserveDocumentCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.DocumentId is null || command.DocumentId == Guid.Empty)
            {
                context.AddFailure("document_id", command.DocumentId is null ? "The document id field is required." : "The document id field must be a valid UUID.");
            }

            if (!string.IsNullOrWhiteSpace(command.DocumentType) && !string.Equals(command.DocumentType, PreservationDocumentClasses.Document, StringComparison.Ordinal))
            {
                context.AddFailure("document_type", "The selected document type is invalid.");
            }
        });
    }
}
