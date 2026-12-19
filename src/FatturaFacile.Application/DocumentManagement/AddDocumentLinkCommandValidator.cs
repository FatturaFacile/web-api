// <copyright file="AddDocumentLinkCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Checks <see cref="AddDocumentLinkCommand"/>; the type and the record are checked against the link registry by the handler.</summary>
public sealed class AddDocumentLinkCommandValidator : AbstractValidator<AddDocumentLinkCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AddDocumentLinkCommandValidator"/> class.</summary>
    public AddDocumentLinkCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrWhiteSpace(command.LinkableType))
            {
                context.AddFailure("linkable_type", "The linkable type field is required.");
            }
            else
            {
                DmsUploadRules.MaxLength(command.LinkableType, "linkable_type", 100, context);
            }

            if (command.LinkableId is null)
            {
                context.AddFailure("linkable_id", "The linkable id field is required.");
            }
            else if (command.LinkableId == Guid.Empty)
            {
                context.AddFailure("linkable_id", "The linkable id field must be a valid UUID.");
            }
        });
    }
}
