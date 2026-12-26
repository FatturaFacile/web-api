// <copyright file="CreateWorkflowDelegationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Workflows;
using FluentValidation;

namespace FatturaFacile.Application.Workflows.Delegations;

/// <summary>Rules of a new delegation.</summary>
public sealed class CreateWorkflowDelegationCommandValidator : AbstractValidator<CreateWorkflowDelegationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateWorkflowDelegationCommandValidator"/> class.</summary>
    public CreateWorkflowDelegationCommandValidator()
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "delegate_user_id", command.DelegateUserId, Presence.Required);
            ContractRules.OneOf(failures, "scope", command.Scope, Presence.Required, WorkflowDelegationScopes.All);
            _ = ContractRules.Filled(failures, "starts_at", command.StartsAt, Presence.Required);
            _ = ContractRules.Filled(failures, "ends_at", command.EndsAt, Presence.Required);
            if (command.EndsAt.Value < command.StartsAt.Value)
            {
                ContractRules.Add(failures, "ends_at", "The ends at field must be a date after or equal to starts at.");
            }

            ContractRules.Text(failures, "reason", command.Reason, Presence.Optional, 1000);
            ContractRules.Amount(failures, "amount_cap", command.AmountCap, Presence.Optional, 0m, max: null);
            if (command.DocumentTypes.Value is { } types && (types.Count > 20 || types.Any(t => t.Length > 100)))
            {
                ContractRules.Add(failures, "document_types", "The document types field must have at most 20 items of at most 100 characters.");
            }
        });
    }
}
