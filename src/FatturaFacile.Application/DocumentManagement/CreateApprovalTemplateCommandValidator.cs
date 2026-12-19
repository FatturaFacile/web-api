// <copyright file="CreateApprovalTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Validates <see cref="CreateApprovalTemplateCommand"/>.</summary>
public sealed class CreateApprovalTemplateCommandValidator : AbstractValidator<CreateApprovalTemplateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateApprovalTemplateCommandValidator"/> class.</summary>
    public CreateApprovalTemplateCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
            DmsTemplateRules.Check(command.Name, command.DocumentType, command.Steps, creating: true, context));
    }
}
