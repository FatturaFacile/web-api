// <copyright file="AddCmmsTimeLogCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Validates <see cref="AddCmmsTimeLogCommand"/>.</summary>
public sealed class AddCmmsTimeLogCommandValidator : AbstractValidator<AddCmmsTimeLogCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AddCmmsTimeLogCommandValidator"/> class.</summary>
    public AddCmmsTimeLogCommandValidator()
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "started_at", command.StartedAt, Presence.Required);
            _ = ContractRules.Filled(failures, "ended_at", command.EndedAt, Presence.Required);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 2000);
            if (command.EndedAt.Value < command.StartedAt.Value)
            {
                ContractRules.Add(failures, "ended_at", "The ended at field must be a date after or equal to started at.");
            }
        });
    }
}
