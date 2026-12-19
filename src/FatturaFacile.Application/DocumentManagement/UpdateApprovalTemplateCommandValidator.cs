// <copyright file="UpdateApprovalTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Validates <see cref="UpdateApprovalTemplateCommand"/>.</summary>
public sealed class UpdateApprovalTemplateCommandValidator : AbstractValidator<UpdateApprovalTemplateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateApprovalTemplateCommandValidator"/> class.</summary>
    public UpdateApprovalTemplateCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            DmsTemplateRules.Check(command.Name.Value, command.DocumentType.Value, command.Steps, creating: false, context);
            if (command.Name is { HasValue: true, Value: not null } name && string.IsNullOrWhiteSpace(name.Value))
            {
                context.AddFailure("name", "The name field must be a string.");
            }
        });
    }
}
