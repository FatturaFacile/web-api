// <copyright file="ImportAttachmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Validates <see cref="ImportAttachmentCommand"/>.</summary>
public sealed class ImportAttachmentCommandValidator : AbstractValidator<ImportAttachmentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ImportAttachmentCommandValidator"/> class.</summary>
    public ImportAttachmentCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.AttachmentId is null || command.AttachmentId == Guid.Empty)
            {
                context.AddFailure("attachment_id", "The attachment id field is required.");
            }

            if (command.FolderId == Guid.Empty)
            {
                context.AddFailure("folder_id", "The folder id field must be a valid UUID.");
            }
        });
    }
}
