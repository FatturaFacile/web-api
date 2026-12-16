// <copyright file="CompleteWorkOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.AssetManagement;
using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Validates <see cref="CompleteWorkOrderCommand"/> (Laravel "CompleteMaintenanceWorkOrderRequest").</summary>
public sealed class CompleteWorkOrderCommandValidator : AbstractValidator<CompleteWorkOrderCommand>
{
    private const decimal MaxMoney = 9_999_999_999_999.99m;
    private const int NotesLimit = 5000;
    private const int PartsLimit = 200;
    private const int DescriptionLimit = 255;

    /// <summary>Initializes a new instance of the <see cref="CompleteWorkOrderCommandValidator"/> class.</summary>
    public CompleteWorkOrderCommandValidator()
    {
            this.Check((command, failures) =>
            {
                AssetRules.DecimalPlaces(failures, "downtime_hours", command.DowntimeHours, 2, 0m, MaxMoney);
                AssetRules.DecimalPlaces(failures, "labor_cost", command.LaborCost, 2, 0m, MaxMoney);
                AssetRules.DecimalPlaces(failures, "parts_cost", command.PartsCost, 2, 0m, MaxMoney);
                AssetRules.DecimalPlaces(failures, "external_service_cost", command.ExternalServiceCost, 2, 0m, MaxMoney);
                AssetRules.DecimalPlaces(failures, "meter_reading", command.MeterReading, 2, 0m, MaxMoney);
                ContractRules.OneOf(failures, "condition_after_maintenance", command.ConditionAfterMaintenance, Presence.Optional, AssetLookups.Conditions);
                ContractRules.Text(failures, "resolution_notes", command.ResolutionNotes, Presence.Optional, NotesLimit);
                if (command.PartsConsumed.Value is not { } parts)
                {
                    return;
                }

                if (parts.Count > PartsLimit)
                {
                    ContractRules.Add(failures, "parts_consumed", "The parts consumed field must not have more than 200 items.");
                }
                else if (parts.Any(p => string.IsNullOrWhiteSpace(p.Description) || p.Description.Length > DescriptionLimit || p.Quantity is < 0m))
                {
                    ContractRules.Add(failures, "parts_consumed", "Every consumed part needs a description of at most 255 characters and a quantity of at least 0.");
                }
            });
    }
}
