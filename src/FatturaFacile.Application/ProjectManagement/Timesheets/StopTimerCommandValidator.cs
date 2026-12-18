// <copyright file="StopTimerCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Validates <see cref="StopTimerCommand"/>.</summary>
public sealed class StopTimerCommandValidator : AbstractValidator<StopTimerCommand>
{
    /// <summary>Initializes a new instance of the <see cref="StopTimerCommandValidator"/> class.</summary>
    public StopTimerCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "description", command.Description, Presence.Optional, 2000));
    }
}
