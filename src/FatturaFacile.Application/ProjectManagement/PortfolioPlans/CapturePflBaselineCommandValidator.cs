// <copyright file="CapturePflBaselineCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Validates <see cref="CapturePflBaselineCommand"/>.</summary>
public sealed class CapturePflBaselineCommandValidator : AbstractValidator<CapturePflBaselineCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CapturePflBaselineCommandValidator"/> class.</summary>
    public CapturePflBaselineCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "name", command.Name, Presence.Required, 255));
    }
}
