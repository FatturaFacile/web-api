// <copyright file="RejectEngineeringChangeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProductionMasterData.EngineeringChanges;

/// <summary>Validates <see cref="RejectEngineeringChangeCommand"/>.</summary>
public sealed class RejectEngineeringChangeCommandValidator : AbstractValidator<RejectEngineeringChangeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RejectEngineeringChangeCommandValidator"/> class.</summary>
    public RejectEngineeringChangeCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "reason", command.Reason, Presence.Required, 1000));
    }
}
