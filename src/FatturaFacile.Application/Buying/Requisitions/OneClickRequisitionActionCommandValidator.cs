// <copyright file="OneClickRequisitionActionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Validates <see cref="OneClickRequisitionActionCommand"/> with the rules of Laravel "OneClickApprovalActionRequest": the
/// token has 20 to 4096 characters, the action is "approve" or "reject", a rejection carries a comment of 3 to 2000 characters.
/// </summary>
public sealed class OneClickRequisitionActionCommandValidator : AbstractValidator<OneClickRequisitionActionCommand>
{
    private const int TokenMinLength = 20;
    private const int TokenMaxLength = 4096;
    private const int CommentMinLength = 3;
    private const int CommentMaxLength = 2000;

    /// <summary>
    /// Initializes a new instance of the <see cref="OneClickRequisitionActionCommandValidator"/> class.
    /// </summary>
    public OneClickRequisitionActionCommandValidator()
    {
        _ = RuleFor(c => c.Token)
            .NotEmpty()
            .WithMessage("The approval token is required.")
            .MinimumLength(TokenMinLength)
            .WithMessage($"The token field must be at least {TokenMinLength} characters.")
            .MaximumLength(TokenMaxLength)
            .WithMessage($"The token field must not be greater than {TokenMaxLength} characters.")
            .OverridePropertyName("token");
        _ = RuleFor(c => c.Action)
            .Must(action => string.Equals(action, "approve", StringComparison.Ordinal) || string.Equals(action, "reject", StringComparison.Ordinal))
            .WithMessage("The action must be approve or reject.")
            .OverridePropertyName("action");
        _ = RuleFor(c => c.Comment)
            .NotEmpty()
            .WithMessage("A comment is required to reject a requisition.")
            .When(c => string.Equals(c.Action, "reject", StringComparison.Ordinal))
            .OverridePropertyName("comment");
        _ = RuleFor(c => c.Comment)
            .MinimumLength(CommentMinLength)
            .WithMessage($"The comment field must be at least {CommentMinLength} characters.")
            .MaximumLength(CommentMaxLength)
            .WithMessage($"The comment field must not be greater than {CommentMaxLength} characters.")
            .When(c => !string.IsNullOrEmpty(c.Comment))
            .OverridePropertyName("comment");
    }
}
