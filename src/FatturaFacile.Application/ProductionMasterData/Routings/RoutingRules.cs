// <copyright file="RoutingRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Manufacturing;
using FluentValidation.Results;

namespace FatturaFacile.Application.ProductionMasterData.Routings;

/// <summary>The field rules of routing forms.</summary>
public static class RoutingRules
{
    private const decimal MaxMinutes = 9_999_999m;

    private const int MaxOperations = 200;

    /// <summary>Checks the form.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The form.</param>
    /// <param name="creating">Whether the routing is new.</param>
    public static void Check(ICollection<ValidationFailure> failures, RoutingFields body, bool creating)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        var required = creating ? Presence.Required : Presence.RequiredWhenSent;
        _ = ContractRules.Filled(failures, "mfg_item_id", body.MfgItemId, required);
        ContractRules.Text(failures, "name", body.Name, required, 200);
        ContractRules.Text(failures, "revision", body.Revision, Presence.Optional, 20);
        ContractRules.Text(failures, "notes", body.Notes, Presence.Optional, 5000);
        ContractRules.OneOf(failures, "status", body.Status, Presence.RequiredWhenSent, ManufacturingVocabulary.RoutingStatuses);
        if (body.EffectiveFrom.Value is { } from && body.EffectiveTo.Value is { } to && to < from)
        {
            MasterDataRules.Invalid(failures, "effective_to");
        }

        if (body.Operations.Value is { Count: > 0 and <= MaxOperations } operations)
        {
            CheckOperations(failures, operations);
        }
        else if (creating || body.Operations.HasValue)
        {
            ContractRules.Add(failures, "operations", "A routing needs between 1 and 200 operations.");
        }
    }

    private static void CheckOperations(ICollection<ValidationFailure> failures, IReadOnlyList<RoutingOperationInput> operations)
    {
        for (var index = 0; index < operations.Count; index++)
        {
            var line = operations[index];
            var prefix = string.Create(CultureInfo.InvariantCulture, $"operations.{index}.");
            ContractRules.Text(failures, prefix + "operation_code", line.OperationCode, Presence.Required, 50);
            ContractRules.Text(failures, prefix + "name", line.Name, Presence.Required, 200);
            ContractRules.Text(failures, prefix + "description", line.Description, Presence.Optional, 5000);
            _ = ContractRules.Filled(failures, prefix + "work_center_id", line.WorkCenterId, Presence.Required);
            ContractRules.OneOf(failures, prefix + "operation_type", line.OperationType, Presence.Optional, ManufacturingVocabulary.OperationTypes);
            MasterDataRules.Range(failures, prefix + "sequence", line.Sequence, Presence.Optional, 1, 99999);
            MasterDataRules.Range(failures, prefix + "required_operators", line.RequiredOperators, Presence.Optional, 1, 100);
            Minutes(failures, prefix + "setup_time_minutes", line.SetupTimeMinutes);
            Minutes(failures, prefix + "run_time_minutes_per_unit", line.RunTimeMinutesPerUnit);
            Minutes(failures, prefix + "labor_time_minutes_per_unit", line.LaborTimeMinutesPerUnit);
            Minutes(failures, prefix + "queue_time_minutes", line.QueueTimeMinutes);
            Minutes(failures, prefix + "wait_time_minutes", line.WaitTimeMinutes);
            Minutes(failures, prefix + "teardown_time_minutes", line.TeardownTimeMinutes);
            Minutes(failures, prefix + "post_operation_wait_minutes", line.PostOperationWaitMinutes);
            Minutes(failures, prefix + "move_time_minutes", line.MoveTimeMinutes);
            ContractRules.Amount(failures, prefix + "overlap_transfer_batch_qty", line.OverlapTransferBatchQty, Presence.Optional, 0m, MasterDataRules.MaxAmount);
            ContractRules.Amount(failures, prefix + "subcontract_unit_cost", line.SubcontractUnitCost, Presence.Optional, 0m, MasterDataRules.MaxAmount);
            Unavailable(failures, prefix + "machine_center_id", line.MachineCenterId);
            Unavailable(failures, prefix + "quality_plan_id", line.QualityPlanId);
            Unavailable(failures, prefix + "linked_quality_control_point_id", line.LinkedQualityControlPointId);
            Unavailable(failures, prefix + "work_instruction_doc_id", line.WorkInstructionDocId);
            CheckAlternates(failures, prefix + "alternate_work_center_ids", line.AlternateWorkCenterIds.Value);
            CheckComponents(failures, prefix + "bom_components", line.BomComponents.Value);
        }
    }

    private static void CheckAlternates(ICollection<ValidationFailure> failures, string field, IReadOnlyList<string>? alternates)
    {
        if (alternates is not null
            && (alternates.Count > 20
                || alternates.Any(a => !Guid.TryParse(a, out _))
                || alternates.ToHashSet(StringComparer.OrdinalIgnoreCase).Count != alternates.Count))
        {
            MasterDataRules.Invalid(failures, field);
        }
    }

    private static void CheckComponents(ICollection<ValidationFailure> failures, string field, IReadOnlyList<RoutingComponentInput>? components)
    {
        if (components is null)
        {
            return;
        }

        if (components.Count > 200
            || components.Any(c => c.BomComponentId.Value is null || c.Notes.Value?.Length > 1000)
            || components.Select(c => c.BomComponentId.Value).ToHashSet().Count != components.Count)
        {
            MasterDataRules.Invalid(failures, field);
        }
    }

    private static void Minutes(ICollection<ValidationFailure> failures, string field, Optional<decimal?> value) =>
        ContractRules.Amount(failures, field, value, Presence.Optional, 0m, MaxMinutes);

    private static void Unavailable(ICollection<ValidationFailure> failures, string field, Optional<Guid?> value)
    {
        // ponytail: machines, quality plans and documents arrive later; reject their ids instead of storing them unchecked.
        if (value.Value is not null)
        {
            MasterDataRules.Invalid(failures, field);
        }
    }
}
