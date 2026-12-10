// <copyright file="DecideApprovalCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Mobile.Approvals;

/// <summary>
/// Validates <see cref="DecideApprovalCommand"/>.
/// </summary>
public sealed class DecideApprovalCommandValidator : AbstractValidator<DecideApprovalCommand>
{
    /// <summary>The decision that approves the step.</summary>
    public const string Approved = "approved";

    /// <summary>The decision that rejects the step.</summary>
    public const string Rejected = "rejected";

    private static readonly string[] Decisions = [Approved, Rejected];

    /// <summary>Initializes a new instance of the <see cref="DecideApprovalCommandValidator"/> class.</summary>
    public DecideApprovalCommandValidator()
    {
        _ = RuleFor(c => c.Decision)
            .NotEmpty()
            .WithMessage("The decision field is required.");
        _ = RuleFor(c => c.Decision)
            .Must(value => Decisions.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected decision is invalid.")
            .When(c => !string.IsNullOrEmpty(c.Decision));
        _ = RuleFor(c => c.Comment)
            .MaximumLength(1000)
            .WithMessage("The comment field must not be greater than 1000 characters.");
        _ = RuleFor(c => c.IdempotencyKey)
            .MaximumLength(100)
            .WithMessage("The idempotency key field must not be greater than 100 characters.")
            .OverridePropertyName("idempotency_key");
    }
}
