// <copyright file="TelemetryPingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProductionMasterData.Machines;

/// <summary>Validates a telemetry ping.</summary>
public sealed class TelemetryPingCommandValidator : AbstractValidator<TelemetryPingCommand>
{
    private static readonly string[] Statuses = ["online", "idle", "fault"];

    private static readonly string[] Losses = ["equipment_failure", "setup_adjustment", "minor_stops", "reduced_speed", "process_defects", "startup_rejects"];

    /// <summary>Initializes a new instance of the <see cref="TelemetryPingCommandValidator"/> class.</summary>
    public TelemetryPingCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "telemetry_endpoint_key", command.TelemetryEndpointKey, Presence.Required, 120);
            ContractRules.OneOf(failures, "status", command.Status, Presence.Optional, Statuses);
            ContractRules.OneOf(failures, "loss_category", command.LossCategory, Presence.Optional, Losses);
            ContractRules.Amount(failures, "unplanned_downtime_minutes", command.UnplannedDowntimeMinutes, Presence.Optional, 0m, 9_999_999m);
            ContractRules.Amount(failures, "good_units", command.GoodUnits, Presence.Optional, 0m, MasterDataRules.MaxAmount);
            ContractRules.Amount(failures, "scrap_units", command.ScrapUnits, Presence.Optional, 0m, MasterDataRules.MaxAmount);
            ContractRules.Amount(failures, "rework_units", command.ReworkUnits, Presence.Optional, 0m, MasterDataRules.MaxAmount);
            var start = command.PeriodStart.Value;
            var end = command.PeriodEnd.Value;
            if ((start is null) != (end is null))
            {
                MasterDataRules.Invalid(failures, start is null ? "period_start" : "period_end");
            }
            else if (end <= start)
            {
                MasterDataRules.Invalid(failures, "period_end");
            }
        });
    }
}
