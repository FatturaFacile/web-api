// <copyright file="SignOffDepartmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Plm;
using FluentValidation;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Validates a sign-off.</summary>
public sealed class SignOffDepartmentCommandValidator : AbstractValidator<SignOffDepartmentCommand>
{
    private static readonly string[] Decisions = ["approve", "reject"];

    /// <summary>Initializes a new instance of the <see cref="SignOffDepartmentCommandValidator"/> class.</summary>
    public SignOffDepartmentCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "department", command.Department, Presence.Required, PlmVocabulary.ApprovalDepartments);
            ContractRules.Text(failures, "actor_role", command.ActorRole, Presence.Optional, 64);
            ContractRules.OneOf(failures, "decision", command.Decision, Presence.Required, Decisions);
            ContractRules.Text(failures, "comment", command.Comment, Presence.Optional, 2000);
            if (string.Equals(command.Decision.Value, "reject", StringComparison.Ordinal) && !command.Comment.IsFilled())
            {
                ContractRules.Add(failures, "comment", "A rejection needs a comment.");
            }
        });
    }
}
