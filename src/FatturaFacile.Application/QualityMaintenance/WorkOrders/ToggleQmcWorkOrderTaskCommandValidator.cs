// <copyright file="ToggleQmcWorkOrderTaskCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>Validates <see cref="ToggleQmcWorkOrderTaskCommand"/>.</summary>
public sealed class ToggleQmcWorkOrderTaskCommandValidator : AbstractValidator<ToggleQmcWorkOrderTaskCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ToggleQmcWorkOrderTaskCommandValidator"/> class.</summary>
    public ToggleQmcWorkOrderTaskCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 2000));
    }
}
