// <copyright file="LogQmcWorkOrderDowntimeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>Validates <see cref="LogQmcWorkOrderDowntimeCommand"/>.</summary>
public sealed class LogQmcWorkOrderDowntimeCommandValidator : AbstractValidator<LogQmcWorkOrderDowntimeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="LogQmcWorkOrderDowntimeCommandValidator"/> class.</summary>
    public LogQmcWorkOrderDowntimeCommandValidator()
    {
        this.Check((command, failures) =>
        {
            if (command.Minutes.Value is not (>= 1 and <= 525_600))
            {
                ContractRules.Add(failures, "minutes", "The minutes field must be between 1 and 525600.");
            }
        });
    }
}
