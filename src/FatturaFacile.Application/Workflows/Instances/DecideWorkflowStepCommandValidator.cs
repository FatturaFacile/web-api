// <copyright file="DecideWorkflowStepCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Workflows;
using FluentValidation;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>Rules of a decision.</summary>
public sealed class DecideWorkflowStepCommandValidator : AbstractValidator<DecideWorkflowStepCommand>
{
    /// <summary>Initializes a new instance of the <see cref="DecideWorkflowStepCommandValidator"/> class.</summary>
    public DecideWorkflowStepCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "decision", command.Decision, Presence.Required, WorkflowDecisionSpellings.All);
            var decision = WorkflowDecisionSpellings.Canonical(command.Decision.Value ?? string.Empty);
            var needsReason = string.Equals(decision, WorkflowDecisionTypes.Rejected, StringComparison.Ordinal)
                || string.Equals(decision, WorkflowDecisionTypes.RequestChanges, StringComparison.Ordinal);
            ContractRules.Text(failures, "comment", command.Comment, Presence.Optional, 2000);
            if (needsReason && string.IsNullOrWhiteSpace(command.Comment.Value))
            {
                ContractRules.Add(failures, "comment", "The comment field is required.");
            }

            if (string.Equals(decision, WorkflowDecisionTypes.Reassign, StringComparison.Ordinal) && command.ReassignToUserId.Value is null)
            {
                ContractRules.Add(failures, "reassign_to_user_id", "The reassign to user id field is required.");
            }

            ContractRules.Text(failures, "idempotency_key", command.BodyKey, Presence.Optional, 64);
            ContractRules.Text(failures, "signature_payload", command.SignaturePayloadJson, Presence.Optional, WorkflowJson.MaxLength);
        });
    }
}
