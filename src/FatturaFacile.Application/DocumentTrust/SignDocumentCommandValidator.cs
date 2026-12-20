// <copyright file="SignDocumentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentTrust;
using FluentValidation;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Validates <see cref="SignDocumentCommand"/>.</summary>
public sealed class SignDocumentCommandValidator : AbstractValidator<SignDocumentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SignDocumentCommandValidator"/> class.</summary>
    public SignDocumentCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.DocumentId is null)
            {
                context.AddFailure("document_id", "The document id field is required.");
            }
            else if (command.DocumentId == Guid.Empty)
            {
                context.AddFailure("document_id", "The document id field must be a valid UUID.");
            }

            if (!string.IsNullOrEmpty(command.DocumentType) && !string.Equals(command.DocumentType, PreservationDocumentClasses.Document, StringComparison.Ordinal))
            {
                context.AddFailure("document_type", "The selected document type is invalid.");
            }
        });
    }
}
