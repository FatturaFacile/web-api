// <copyright file="AssignConversationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Communication;

/// <summary>Validates <see cref="AssignConversationCommand"/>.</summary>
public sealed class AssignConversationCommandValidator : AbstractValidator<AssignConversationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AssignConversationCommandValidator"/> class.</summary>
    public AssignConversationCommandValidator()
    {
        _ = RuleFor(c => c.Input).Must(i => i.HasUserId).OverridePropertyName("user_id").WithMessage("Send the user, or null to unassign.");
    }
}
