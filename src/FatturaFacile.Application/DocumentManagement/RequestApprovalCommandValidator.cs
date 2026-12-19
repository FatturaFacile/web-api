// <copyright file="RequestApprovalCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Validates <see cref="RequestApprovalCommand"/>.</summary>
public sealed class RequestApprovalCommandValidator : AbstractValidator<RequestApprovalCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RequestApprovalCommandValidator"/> class.</summary>
    public RequestApprovalCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.TemplateId is null || command.TemplateId == Guid.Empty)
            {
                context.AddFailure("template_id", "The template id field is required.");
            }

            DmsUploadRules.MaxLength(command.Note, "note", 500, context);
        });
    }
}
