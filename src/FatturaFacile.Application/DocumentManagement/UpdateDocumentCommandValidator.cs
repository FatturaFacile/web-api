// <copyright file="UpdateDocumentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using FluentValidation;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Validates <see cref="UpdateDocumentCommand"/>.</summary>
public sealed class UpdateDocumentCommandValidator : AbstractValidator<UpdateDocumentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateDocumentCommandValidator"/> class.</summary>
    public UpdateDocumentCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.Title.HasValue)
            {
                if (string.IsNullOrWhiteSpace(command.Title.Value))
                {
                    context.AddFailure("title", "The title field must be a string.");
                }

                DmsUploadRules.MaxLength(command.Title.Value, "title", 255, context);
            }

            if (command.Status.HasValue && (command.Status.Value is null || !DmsDocumentStatuses.All.Contains(command.Status.Value, StringComparer.Ordinal)))
            {
                context.AddFailure("status", "The selected status is invalid.");
            }
        });
    }
}
