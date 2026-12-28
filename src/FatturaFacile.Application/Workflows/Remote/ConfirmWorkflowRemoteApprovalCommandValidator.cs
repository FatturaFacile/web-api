// <copyright file="ConfirmWorkflowRemoteApprovalCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Workflows.Remote;

/// <summary>Rules of <see cref="ConfirmWorkflowRemoteApprovalCommand"/>.</summary>
public sealed class ConfirmWorkflowRemoteApprovalCommandValidator : AbstractValidator<ConfirmWorkflowRemoteApprovalCommand>
{
    private const int MinTokenLength = 32;

    /// <summary>Initializes a new instance of the <see cref="ConfirmWorkflowRemoteApprovalCommandValidator"/> class.</summary>
    public ConfirmWorkflowRemoteApprovalCommandValidator()
    {
        this.Check((command, failures) =>
        {
            if (command.TokenInBody && (command.Token?.Length ?? 0) < MinTokenLength)
            {
                ContractRules.Add(failures, "token", "The token field must be at least 32 characters.");
            }

            ContractRules.OneOf(failures, "action", command.Action, Presence.Required, WorkflowRemoteActions.All);
            if (command.Confirm.Value is not true)
            {
                ContractRules.Add(failures, "confirm", "The confirm field must be accepted.");
            }

            ContractRules.Text(failures, "comment", command.Comment, Presence.Optional, 1000);
            if (!command.TokenInBody
                && string.Equals(command.Action.Value, WorkflowRemoteActions.Reject, StringComparison.Ordinal)
                && string.IsNullOrWhiteSpace(command.Comment.Value))
            {
                ContractRules.Add(failures, "comment", "The comment field is required.");
            }

            ContractRules.Text(failures, "password", command.Password, Presence.Optional, 255);
            ContractRules.Text(failures, "otp", command.Otp, Presence.Optional, 32);
        });
    }
}
