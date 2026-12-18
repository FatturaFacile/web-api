// <copyright file="CreateDelegationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Validates <see cref="CreateDelegationCommand"/>.</summary>
public sealed class CreateDelegationCommandValidator : AbstractValidator<CreateDelegationCommand>
{
    private const int MaxReason = 255;

    /// <summary>Initializes a new instance of the <see cref="CreateDelegationCommandValidator"/> class.</summary>
    public CreateDelegationCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.DelegateUserId is null)
            {
                context.AddFailure("delegate_user_id", "The delegate user id field is required.");
            }

            if (command.ValidFrom is null)
            {
                context.AddFailure("valid_from", "The valid from field is required.");
            }

            if (command.ValidTo is null)
            {
                context.AddFailure("valid_to", "The valid to field is required.");
            }
            else if (command.ValidFrom is { } from && command.ValidTo < from)
            {
                context.AddFailure("valid_to", "The valid to field must be a date after or equal to valid from.");
            }

            if (command.Reason is { } reason && reason.Length > MaxReason)
            {
                context.AddFailure("reason", "The reason field must not be greater than 255 characters.");
            }
        });
    }
}
