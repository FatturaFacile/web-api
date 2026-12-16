// <copyright file="AddCaseActionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.CreditManagement;
using FluentValidation;

namespace FatturaFacile.Application.CreditManagement.Cases;

/// <summary>Validates <see cref="AddCaseActionCommand"/> (Laravel "CaseActionRequest").</summary>
public sealed class AddCaseActionCommandValidator : AbstractValidator<AddCaseActionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AddCaseActionCommandValidator"/> class.</summary>
    public AddCaseActionCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "action_type", command.ActionType, Presence.Required, CreditActionTypes.Manual);
            ContractRules.Text(failures, "channel", command.Channel, Presence.Optional, 30);
            ContractRules.Text(failures, "outcome", command.Outcome, Presence.Optional, 2000);
        });
    }
}
