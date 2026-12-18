// <copyright file="ApproveSalCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Validates <see cref="ApproveSalCommand"/>.</summary>
public sealed class ApproveSalCommandValidator : AbstractValidator<ApproveSalCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ApproveSalCommandValidator"/> class.</summary>
    public ApproveSalCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Amount(failures, "tax_rate", command.TaxRate, Presence.Required, 0m, 100m);
            ContractRules.Text(failures, "approved_by", command.ApprovedBy, Presence.Optional, 150);
        });
    }
}
