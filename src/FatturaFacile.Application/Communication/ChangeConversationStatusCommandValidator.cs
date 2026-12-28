// <copyright file="ChangeConversationStatusCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using FluentValidation;

namespace FatturaFacile.Application.Communication;

/// <summary>Validates <see cref="ChangeConversationStatusCommand"/>.</summary>
public sealed class ChangeConversationStatusCommandValidator : AbstractValidator<ChangeConversationStatusCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ChangeConversationStatusCommandValidator"/> class.</summary>
    public ChangeConversationStatusCommandValidator()
    {
        _ = RuleFor(c => c.Input.Status).Must(v => ConversationStatuses.All.Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("status").WithMessage("Unsupported status.");
    }
}
