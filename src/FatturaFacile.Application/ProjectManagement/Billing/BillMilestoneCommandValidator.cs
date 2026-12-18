// <copyright file="BillMilestoneCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Validates <see cref="BillMilestoneCommand"/>.</summary>
public sealed class BillMilestoneCommandValidator : AbstractValidator<BillMilestoneCommand>
{
    /// <summary>Initializes a new instance of the <see cref="BillMilestoneCommandValidator"/> class.</summary>
    public BillMilestoneCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Amount(failures, "tax_rate", command.TaxRate, Presence.Required, 0m, 100m));
    }
}
