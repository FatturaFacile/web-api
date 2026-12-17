// <copyright file="UpdateEightDActionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>Validates <see cref="UpdateEightDActionCommand"/>.</summary>
public sealed class UpdateEightDActionCommandValidator : AbstractValidator<UpdateEightDActionCommand>
{
    private static readonly string[] Targets = ["in_progress", "cancelled"];

    /// <summary>Initializes a new instance of the <see cref="UpdateEightDActionCommandValidator"/> class.</summary>
    /// <param name="rules">The rules.</param>
    public UpdateEightDActionCommandValidator(EightDValidation rules)
    {
        this.Check((command, failures) =>
        {
            EightDActionRules.Check(failures, command, Presence.RequiredWhenSent);
            ContractRules.OneOf(failures, "status", command.Status, Presence.Optional, Targets);
            if (command.Discipline.HasValue)
            {
                ContractRules.Add(failures, "discipline", "The discipline field is prohibited.");
            }

            if (command.Type.HasValue)
            {
                ContractRules.Add(failures, "type", "The type field is prohibited.");
            }
        });
        this.CheckLookups((command, failures, cancellationToken) => rules.CheckMemberAsync(failures, "assignee_id", command.AssigneeId.Value, cancellationToken));
    }
}
