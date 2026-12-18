// <copyright file="ApproveDerogationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.ControlTower;

/// <summary>Validates <see cref="ApproveDerogationCommand"/>.</summary>
public sealed class ApproveDerogationCommandValidator : AbstractValidator<ApproveDerogationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ApproveDerogationCommandValidator"/> class.</summary>
    public ApproveDerogationCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "decision_notes", command.DecisionNotes, Presence.Optional, 2000));
    }
}
