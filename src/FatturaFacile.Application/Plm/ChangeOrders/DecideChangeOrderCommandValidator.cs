// <copyright file="DecideChangeOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Validates a decision.</summary>
public sealed class DecideChangeOrderCommandValidator : AbstractValidator<DecideChangeOrderCommand>
{
    private static readonly string[] Decisions = ["approve", "reject"];

    /// <summary>Initializes a new instance of the <see cref="DecideChangeOrderCommandValidator"/> class.</summary>
    public DecideChangeOrderCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "decision", command.Decision, Presence.Required, Decisions);
            ContractRules.Text(failures, "comment", command.Comment, Presence.Optional, 2000);
            if (string.Equals(command.Decision.Value, "reject", StringComparison.Ordinal) && !command.Comment.IsFilled())
            {
                ContractRules.Add(failures, "comment", "A rejection needs a comment.");
            }
        });
    }
}
