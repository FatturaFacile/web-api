// <copyright file="DecideApprovalStepCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Validates <see cref="DecideApprovalStepCommand"/>.</summary>
public sealed class DecideApprovalStepCommandValidator : AbstractValidator<DecideApprovalStepCommand>
{
    /// <summary>The decision that approves the open step.</summary>
    public const string Approve = "approve";

    /// <summary>The decision that rejects the request.</summary>
    public const string Reject = "reject";

    private static readonly string[] Decisions = [Approve, Reject];

    /// <summary>Initializes a new instance of the <see cref="DecideApprovalStepCommandValidator"/> class.</summary>
    public DecideApprovalStepCommandValidator()
    {
        _ = RuleFor(c => c).Custom((c, context) =>
        {
            LmFieldRules.OneOf(context, "decision", c.Decision, Decisions, required: true);
            if (string.Equals(c.Decision, Reject, StringComparison.Ordinal) && string.IsNullOrWhiteSpace(c.Comment))
            {
                context.AddFailure("comment", "The comment field is required when decision is reject.");
            }

            LmFieldRules.Text(context, "comment", c.Comment, 1000, required: false);
        });
    }
}
