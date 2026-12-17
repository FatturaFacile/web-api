// <copyright file="QmcPlanWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.AssetManagement.Maintenance;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.QualityMaintenance;

namespace FatturaFacile.Application.QualityMaintenance.MaintenancePlans;

/// <summary>Writes the base plan of the asset module and its extension.</summary>
/// <param name="writer">The plan writer of the asset module.</param>
public sealed class QmcPlanWriter(MaintenancePlanWriter writer)
{
    /// <summary>Copies the fields sent onto the plan and its extension.</summary>
    /// <param name="plan">The plan.</param>
    /// <param name="extension">The extension.</param>
    /// <param name="fields">The fields.</param>
    /// <param name="creating">Whether the plan is being created.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    public Task FillAsync(MaintenancePlan plan, QmcPlanExtension extension, QmcPlanFields fields, bool creating, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(extension);
        ArgumentNullException.ThrowIfNull(fields);
        return FillCoreAsync(plan, extension, fields, creating, cancellationToken);
    }

    private static void Extend(QmcPlanExtension extension, QmcPlanFields fields)
    {
        extension.RecurrenceUnit = fields.RecurrenceUnit.Value ?? extension.RecurrenceUnit;
        extension.RecurrenceInterval = fields.RecurrenceInterval.Value ?? extension.RecurrenceInterval;
        extension.Strategy = fields.Strategy.Value ?? extension.Strategy;
        extension.LotoRequired = fields.LotoRequired.Value ?? extension.LotoRequired;
        extension.SafetyInstructions = fields.SafetyInstructions.Or(extension.SafetyInstructions);
        if (fields.RequiredSkills.HasValue)
        {
            extension.RequiredSkills = JsonSerializer.Serialize(fields.RequiredSkills.Value ?? []);
        }
    }

    private async Task FillCoreAsync(MaintenancePlan plan, QmcPlanExtension extension, QmcPlanFields fields, bool creating, CancellationToken cancellationToken)
    {
        Extend(extension, fields);
        var recurrence = creating || fields.RecurrenceUnit.Value is not null || fields.RecurrenceInterval.Value is not null;
        var type = fields.MaintenanceType;
        if (type.Value is null && (creating || fields.Strategy.Value is not null))
        {
            type = new Optional<string?>(extension.Strategy);
        }

        var form = new CreateMaintenancePlanCommand
        {
            Name = fields.Name,
            AssetId = creating ? fields.AssetId : default,
            MaintenanceType = type,
            TriggerType = fields.TriggerType,
            MeterCode = fields.MeterCode,
            MeterIntervalUnits = fields.MeterIntervalUnits,
            FrequencyDays = recurrence ? new Optional<int?>(QmcPlantVocabulary.UnitDays(extension.RecurrenceUnit) * extension.RecurrenceInterval) : default,
            LeadTimeDays = fields.LeadTimeDays,
            EstimatedDurationHours = fields.EstimatedDurationHours,
            EstimatedCost = fields.EstimatedCost,
            NextDueDate = fields.NextDueDate,
        };
        await writer.FillAsync(plan, form, cancellationToken).ConfigureAwait(false);
        plan.IsActive = fields.IsActive.Value ?? plan.IsActive;
        if (fields.Checklist.HasValue)
        {
            plan.ChecklistJson = QmcChecklist.Write(fields.Checklist.Value ?? []);
        }
    }
}
