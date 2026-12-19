// <copyright file="CreateRetentionPolicyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Validates <see cref="CreateRetentionPolicyCommand"/>.</summary>
public sealed class CreateRetentionPolicyCommandValidator : AbstractValidator<CreateRetentionPolicyCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateRetentionPolicyCommandValidator"/> class.</summary>
    public CreateRetentionPolicyCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
            DmsRetentionRules.Check(command.Name, command.DocumentType, command.RetentionMonths, command.Action, context));
    }
}
