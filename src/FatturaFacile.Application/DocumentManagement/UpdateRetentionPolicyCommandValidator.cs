// <copyright file="UpdateRetentionPolicyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Validates <see cref="UpdateRetentionPolicyCommand"/>.</summary>
public sealed class UpdateRetentionPolicyCommandValidator : AbstractValidator<UpdateRetentionPolicyCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateRetentionPolicyCommandValidator"/> class.</summary>
    public UpdateRetentionPolicyCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
            DmsRetentionRules.Check(command.Name, command.DocumentType, command.RetentionMonths, command.Action, context));
    }
}
