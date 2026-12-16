// <copyright file="ReviseBudgetVersionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Budgeting.Revisions;

/// <summary>Validates <see cref="ReviseBudgetVersionCommand"/>.</summary>
public sealed class ReviseBudgetVersionCommandValidator : AbstractValidator<ReviseBudgetVersionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ReviseBudgetVersionCommandValidator"/> class.</summary>
    public ReviseBudgetVersionCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "name", command.Name, Presence.Optional, 160);
            ContractRules.Text(failures, "description", command.Description, Presence.Optional, 2000);
            ContractRules.Text(failures, "reason", command.Reason, Presence.Required, 1000);
        });
    }
}
