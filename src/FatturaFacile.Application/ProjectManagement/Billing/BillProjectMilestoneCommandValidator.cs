// <copyright file="BillProjectMilestoneCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Validates <see cref="BillProjectMilestoneCommand"/>.</summary>
public sealed class BillProjectMilestoneCommandValidator : AbstractValidator<BillProjectMilestoneCommand>
{
    /// <summary>Initializes a new instance of the <see cref="BillProjectMilestoneCommandValidator"/> class.</summary>
    public BillProjectMilestoneCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Amount(failures, "tax_rate", command.TaxRate, Presence.Required, 0m, 100m));
    }
}
