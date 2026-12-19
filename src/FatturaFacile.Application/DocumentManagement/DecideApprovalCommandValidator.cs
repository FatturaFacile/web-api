// <copyright file="DecideApprovalCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Validates <see cref="DecideApprovalCommand"/>.</summary>
public sealed class DecideApprovalCommandValidator : AbstractValidator<DecideApprovalCommand>
{
    /// <summary>The longest comment.</summary>
    public const int MaxComment = 1000;

    /// <summary>Initializes a new instance of the <see cref="DecideApprovalCommandValidator"/> class.</summary>
    public DecideApprovalCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (!command.Approve && string.IsNullOrWhiteSpace(command.Comment))
            {
                context.AddFailure("comment", "The comment field is required.");
            }

            if (command.Comment is { Length: > MaxComment })
            {
                context.AddFailure("comment", "The comment field must not be greater than 1000 characters.");
            }
        });
    }
}
