// <copyright file="RescheduleProductionOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Validates <see cref="RescheduleProductionOrderCommand"/>.</summary>
public sealed class RescheduleProductionOrderCommandValidator : AbstractValidator<RescheduleProductionOrderCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RescheduleProductionOrderCommandValidator"/> class.</summary>
    public RescheduleProductionOrderCommandValidator()
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "planned_start_date", command.PlannedStartDate, Presence.Required);
            _ = ContractRules.Filled(failures, "planned_end_date", command.PlannedEndDate, Presence.Required);
            if (command.PlannedStartDate.Value is { } from && command.PlannedEndDate.Value is { } to && (to < from || to.DayNumber - from.DayNumber > 366))
            {
                MasterDataRules.Invalid(failures, "planned_end_date");
            }
        });
    }
}
