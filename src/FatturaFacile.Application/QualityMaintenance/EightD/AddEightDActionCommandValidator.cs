// <copyright file="AddEightDActionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.QualityMaintenance;
using FluentValidation;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>Validates <see cref="AddEightDActionCommand"/>.</summary>
public sealed class AddEightDActionCommandValidator : AbstractValidator<AddEightDActionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AddEightDActionCommandValidator"/> class.</summary>
    /// <param name="rules">The rules.</param>
    public AddEightDActionCommandValidator(EightDValidation rules)
    {
        this.Check((command, failures) =>
        {
            EightDActionRules.Check(failures, command, Presence.Required);
            if (ContractRules.Filled(failures, "discipline", command.Discipline, Presence.Required) && !QmcVocabulary.ActionDisciplines.Contains(command.Discipline.Value!.Value))
            {
                ContractRules.Add(failures, "discipline", "The selected discipline is invalid.");
            }

            ContractRules.OneOf(failures, "type", command.Type, Presence.Required, QmcVocabulary.EightDActionTypes);
        });
        this.CheckLookups((command, failures, cancellationToken) => rules.CheckMemberAsync(failures, "assignee_id", command.AssigneeId.Value, cancellationToken));
    }
}
