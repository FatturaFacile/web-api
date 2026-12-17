// <copyright file="RecordOeeLogCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.ShopControl.Oee;

/// <summary>Checks <see cref="RecordOeeLogCommand"/>.</summary>
public sealed class RecordOeeLogCommandValidator : AbstractValidator<RecordOeeLogCommand>
{
    private const decimal MaxMinutes = 9_999_999m;

    private static readonly string[] Sources = ["manual", "mes", "telemetry"];

    private static readonly string[] Losses = ["equipment_failure", "setup_adjustment", "minor_stops", "reduced_speed", "process_defects", "startup_rejects"];

    /// <summary>Initializes a new instance of the <see cref="RecordOeeLogCommandValidator"/> class.</summary>
    /// <param name="centers">The work centers.</param>
    /// <param name="machines">The machines.</param>
    public RecordOeeLogCommandValidator(IRepository<ManufacturingWorkCenter> centers, IRepository<ManufacturingMachine> machines)
    {
        this.Check(Fields);
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.WorkCenterId.Value is { } centerId && await centers.GetByIdAsync(centerId, cancellationToken).ConfigureAwait(false) is null)
            {
                MasterDataRules.Invalid(failures, "work_center_id");
            }

            if (command.MachineCenterId.Value is { } machineId && await machines.GetByIdAsync(machineId, cancellationToken).ConfigureAwait(false) is null)
            {
                MasterDataRules.Invalid(failures, "machine_center_id");
            }
        });
    }

    private static void Fields(RecordOeeLogCommand command, ICollection<ValidationFailure> failures)
    {
        _ = ContractRules.Filled(failures, "work_center_id", command.WorkCenterId, Presence.Required);
        _ = ContractRules.Filled(failures, "period_start", command.PeriodStart, Presence.Required);
        _ = ContractRules.Filled(failures, "period_end", command.PeriodEnd, Presence.Required);
        if (command.PeriodStart.Value is { } start && command.PeriodEnd.Value is { } end && end <= start)
        {
            ContractRules.Add(failures, "period_end", "The period end field must be a date after period start.");
        }

        ContractRules.OneOf(failures, "source", command.Source, Presence.Optional, Sources);
        ContractRules.OneOf(failures, "loss_category", command.LossCategory, Presence.Optional, Losses);
        ContractRules.Amount(failures, "planned_downtime_minutes", command.PlannedDowntimeMinutes, Presence.Optional, 0m, MaxMinutes);
        ContractRules.Amount(failures, "unplanned_downtime_minutes", command.UnplannedDowntimeMinutes, Presence.Optional, 0m, MaxMinutes);
        ContractRules.Amount(failures, "good_units", command.GoodUnits, Presence.Optional, 0m, MasterDataRules.MaxAmount);
        ContractRules.Amount(failures, "scrap_units", command.ScrapUnits, Presence.Optional, 0m, MasterDataRules.MaxAmount);
        ContractRules.Amount(failures, "rework_units", command.ReworkUnits, Presence.Optional, 0m, MasterDataRules.MaxAmount);
        ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 500);
    }
}
