// <copyright file="DraftTimeAndMaterialsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Validates <see cref="DraftTimeAndMaterialsCommand"/>.</summary>
public sealed class DraftTimeAndMaterialsCommandValidator : AbstractValidator<DraftTimeAndMaterialsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="DraftTimeAndMaterialsCommandValidator"/> class.</summary>
    public DraftTimeAndMaterialsCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Amount(failures, "tax_rate", command.TaxRate, Presence.Required, 0m, 100m));
    }
}
