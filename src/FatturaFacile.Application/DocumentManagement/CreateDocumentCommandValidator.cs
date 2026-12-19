// <copyright file="CreateDocumentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Validates <see cref="CreateDocumentCommand"/>.</summary>
public sealed class CreateDocumentCommandValidator : AbstractValidator<CreateDocumentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateDocumentCommandValidator"/> class.</summary>
    public CreateDocumentCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrWhiteSpace(command.Title))
            {
                context.AddFailure("title", "The title field is required.");
            }

            DmsUploadRules.MaxLength(command.Title, "title", 255, context);
            DmsUploadRules.MaxLength(command.Comment, "comment", 500, context);
            DmsUploadRules.Check(command.File, required: true, DmsFileRules.Library, DmsFileRules.MaxKilobytes, context);
        });
    }
}
