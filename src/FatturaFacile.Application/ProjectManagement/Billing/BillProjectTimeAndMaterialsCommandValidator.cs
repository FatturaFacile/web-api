// <copyright file="BillProjectTimeAndMaterialsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Validates <see cref="BillProjectTimeAndMaterialsCommand"/>.</summary>
public sealed class BillProjectTimeAndMaterialsCommandValidator : AbstractValidator<BillProjectTimeAndMaterialsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="BillProjectTimeAndMaterialsCommandValidator"/> class.</summary>
    public BillProjectTimeAndMaterialsCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Amount(failures, "tax_rate", command.TaxRate, Presence.Required, 0m, 100m));
    }
}
